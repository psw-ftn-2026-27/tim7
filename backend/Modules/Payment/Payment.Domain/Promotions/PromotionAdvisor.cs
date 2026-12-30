using Payment.Domain.Discounts;
using Payment.Domain.Sales;
using Payment.Domain.Wallets;

namespace Payment.Domain.Promotions;

public sealed class PromotionAdvisor
{
    public const int Percentage = 50;
    public const int LengthInDays = 14;
    private const int MaxSuggestedProducts = 3;

    public DiscountPeriod ProposedPeriod(DateTime now)
    {
        return new DiscountPeriod(now, now.AddDays(LengthInDays));
    }

    // The candidates are all the author's products for sale; one without a sale in the period has a sale count of 0.
    public PromotionSuggestion Suggest(
        Guid authorId,
        SalesPeriod salesPeriod,
        IReadOnlyCollection<PromotionCandidate> candidates,
        IReadOnlyCollection<Transaction> authorTransactions,
        IReadOnlyCollection<Discount> authorDiscounts,
        DateTime now)
    {
        if (candidates.Count == 0)
        {
            return new PromotionSuggestion([], [], NoSuggestionReason.NothingForSale);
        }

        var saleCounts = candidates.ToDictionary(
            candidate => candidate.EntityId,
            candidate => CountSales(candidate, salesPeriod, authorTransactions));
        var proposedPeriod = ProposedPeriod(now);
        var leastSold = LeastSold(candidates, saleCounts)
            .Select(candidate => new LeastSoldProduct(
                candidate.EntityId,
                candidate.Name,
                saleCounts[candidate.EntityId],
                HasDiscount(candidate, proposedPeriod, authorDiscounts)))
            .ToList();

        var withoutDiscount = candidates
            .Where(candidate => !HasDiscount(candidate, proposedPeriod, authorDiscounts))
            .ToList();
        if (withoutDiscount.Count == 0)
        {
            return new PromotionSuggestion(leastSold, [], NoSuggestionReason.AllProductsDiscounted);
        }

        var chosen = LeastSold(withoutDiscount, saleCounts)
            .OrderByDescending(candidate => candidate.Price)
            .ThenBy(candidate => candidate.Name, StringComparer.InvariantCulture)
            .Take(MaxSuggestedProducts)
            .ToList();
        return new PromotionSuggestion(leastSold, WithDiscountedPrices(authorId, chosen, proposedPeriod, now), null);
    }

    // Sales are the earnings, the same as in the sales analytics.
    private static int CountSales(PromotionCandidate candidate, SalesPeriod salesPeriod, IReadOnlyCollection<Transaction> transactions)
    {
        return transactions.Count(transaction =>
            transaction.Kind == TransactionKind.Earning
            && transaction.EntityId == candidate.EntityId
            && salesPeriod.Contains(transaction.CreatedAt));
    }

    private static List<PromotionCandidate> LeastSold(IReadOnlyCollection<PromotionCandidate> candidates, Dictionary<Guid, int> saleCounts)
    {
        var lowestCount = candidates.Min(candidate => saleCounts[candidate.EntityId]);
        return candidates.Where(candidate => saleCounts[candidate.EntityId] == lowestCount).ToList();
    }

    private static bool HasDiscount(PromotionCandidate candidate, DiscountPeriod proposedPeriod, IReadOnlyCollection<Discount> discounts)
    {
        return discounts.Any(discount =>
            discount.Period.Overlaps(proposedPeriod)
            && discount.Products.Any(product => product.EntityId == candidate.EntityId));
    }

    // The proposed discount is built only to ask it for the prices, so the price rule stays in Discount; it is never stored.
    // Only tours for now, the same as the products an author can put on a discount.
    private static List<SuggestedProduct> WithDiscountedPrices(Guid authorId, List<PromotionCandidate> chosen, DiscountPeriod proposedPeriod, DateTime now)
    {
        var products = chosen
            .Select(candidate => new DiscountedProduct(candidate.EntityId, DiscountedProductKind.Tour, candidate.Name))
            .ToList();
        var productIds = chosen.Select(candidate => candidate.EntityId).ToList();
        var proposedDiscount = new Discount(authorId, productIds, products, Percentage, proposedPeriod, now);

        return chosen
            .Select(candidate => new SuggestedProduct(
                candidate.EntityId,
                candidate.Name,
                candidate.Price,
                proposedDiscount.DiscountedPrice(candidate.Price)))
            .ToList();
    }
}
