using Payment.Domain.Discounts;
using Payment.Domain.Tokens;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Sales;

public sealed class SalesCalculator
{
    // The author's products are the ones for sale now and the ones he has ever earned from.
    public List<Guid> AuthorProductIds(IReadOnlyCollection<Guid> productIdsForSale, IReadOnlyCollection<Transaction> authorTransactions)
    {
        var soldProductIds = Earnings(authorTransactions).Select(earning => earning.EntityId!.Value);
        return productIdsForSale.Union(soldProductIds).ToList();
    }

    // Sales and revenue come from the earnings, because tokens from before discounts existed have a paid price of 0.
    // Without a chosen product, the sales of all the author's products are calculated.
    public SalesReport Calculate(
        SalesPeriod period,
        Guid? chosenProductId,
        IReadOnlyCollection<Guid> authorProductIds,
        IReadOnlyCollection<Transaction> authorTransactions,
        IReadOnlyCollection<PurchaseToken> tokens,
        IReadOnlyCollection<Discount> authorDiscounts)
    {
        if (chosenProductId is not null && !authorProductIds.Contains(chosenProductId.Value))
        {
            throw new DomainException("Only the sales of the author's own products can be seen.");
        }

        IReadOnlyCollection<Guid> productIds = chosenProductId is null ? authorProductIds : [chosenProductId.Value];
        var sales = Earnings(authorTransactions)
            .Where(earning => productIds.Contains(earning.EntityId!.Value) && period.Contains(earning.CreatedAt))
            .ToList();
        var revenue = sales.Sum(sale => sale.Amount);
        var buyerCount = tokens
            .Where(token => productIds.Contains(token.EntityId) && period.Contains(token.PurchasedAt))
            .Select(token => token.UserId)
            .Distinct()
            .Count();
        var discountedCount = sales.Count(sale => IsDiscounted(sale, authorDiscounts));

        return new SalesReport(
            sales.Count,
            revenue,
            buyerCount,
            sales.Count == 0 ? null : (decimal)revenue / sales.Count,
            sales.Count == 0 ? null : 100m * discountedCount / sales.Count,
            WeeklyRevenues(period, sales));
    }

    private static IEnumerable<Transaction> Earnings(IReadOnlyCollection<Transaction> transactions)
    {
        return transactions.Where(transaction => transaction.Kind == TransactionKind.Earning);
    }

    private static bool IsDiscounted(Transaction sale, IReadOnlyCollection<Discount> discounts)
    {
        return discounts.Any(discount =>
            discount.StatusAt(sale.CreatedAt) == DiscountStatus.Active
            && discount.Products.Any(product => product.EntityId == sale.EntityId));
    }

    private static List<WeeklyRevenue> WeeklyRevenues(SalesPeriod period, List<Transaction> sales)
    {
        return period.Weeks()
            .Select(week => new WeeklyRevenue(week, sales.Where(sale => week.Contains(sale.CreatedAt)).Sum(sale => sale.Amount)))
            .ToList();
    }
}
