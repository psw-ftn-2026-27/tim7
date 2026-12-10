using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed class DiscountPlanning
{
    public Discount Create(
        Guid authorId,
        IReadOnlyCollection<Guid> productIds,
        IReadOnlyCollection<DiscountedProduct> productsForSale,
        int percentage,
        DiscountPeriod period,
        IReadOnlyCollection<Discount> otherDiscounts,
        DateTime now)
    {
        var discount = new Discount(authorId, productIds, productsForSale, percentage, period, now);
        EnsureNoOverlap(discount, otherDiscounts);
        return discount;
    }

    // A rejected overlap leaves the database as it was, because the command saves only when this method returns.
    public void Change(
        Discount discount,
        Guid authorId,
        IReadOnlyCollection<Guid> productIds,
        IReadOnlyCollection<DiscountedProduct> productsForSale,
        int percentage,
        DiscountPeriod period,
        IReadOnlyCollection<Discount> otherDiscounts,
        DateTime now)
    {
        discount.Change(authorId, productIds, productsForSale, percentage, period, now);
        EnsureNoOverlap(discount, otherDiscounts);
    }

    // An early ended discount keeps its actual end, so its period lasts only until then.
    private static void EnsureNoOverlap(Discount discount, IReadOnlyCollection<Discount> otherDiscounts)
    {
        var overlaps = otherDiscounts
            .Where(other => other.Id != discount.Id)
            .Where(other => other.Period.Overlaps(discount.Period))
            .Any(other => other.Products.Any(product => discount.Products.Any(discounted => discounted.EntityId == product.EntityId)));
        if (overlaps)
        {
            throw new DomainException("A product cannot be in two discounts whose periods overlap.");
        }
    }
}
