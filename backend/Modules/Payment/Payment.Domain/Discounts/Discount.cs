using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed class Discount : AggregateRoot
{
    private readonly List<DiscountedProduct> _products = [];

    public Guid AuthorId { get; private set; }
    public IReadOnlyList<DiscountedProduct> Products => _products;
    public int Percentage { get; private set; }
    public DiscountPeriod Period { get; private set; } = null!;

    private Discount() { }

    // The products for sale are the author's own products that can be bought, as the application learns them through the contracts.
    public Discount(
        Guid authorId,
        IReadOnlyCollection<Guid> productIds,
        IReadOnlyCollection<DiscountedProduct> productsForSale,
        int percentage,
        DiscountPeriod period,
        DateTime now) : base(Guid.NewGuid())
    {
        AuthorId = authorId;
        Apply(productIds, productsForSale, percentage, period, now);
    }

    public void Change(
        Guid authorId,
        IReadOnlyCollection<Guid> productIds,
        IReadOnlyCollection<DiscountedProduct> productsForSale,
        int percentage,
        DiscountPeriod period,
        DateTime now)
    {
        EnsureIsAuthor(authorId);
        EnsureIsScheduled(now);

        Apply(productIds, productsForSale, percentage, period, now);
    }

    public void EnsureCanBeDeleted(Guid authorId, DateTime now)
    {
        EnsureIsAuthor(authorId);
        EnsureIsScheduled(now);
    }

    public void EndEarly(Guid authorId, DateTime now)
    {
        EnsureIsAuthor(authorId);
        if (StatusAt(now) != DiscountStatus.Active)
        {
            throw new DomainException("Only an active discount can be ended early.");
        }

        Period = new DiscountPeriod(Period.Start, now);
    }

    // Sales during the discount are compared with sales in an equally long period right before it.
    public (DiscountPeriod During, DiscountPeriod Before) StatisticsPeriods(Guid authorId, DateTime now)
    {
        EnsureIsAuthor(authorId);
        if (StatusAt(now) != DiscountStatus.Ended)
        {
            throw new DomainException("Statistics exist only for an ended discount.");
        }

        return (Period, Period.Preceding());
    }

    public DiscountStatus StatusAt(DateTime now)
    {
        if (now < Period.Start)
        {
            return DiscountStatus.Scheduled;
        }
        if (now < Period.End)
        {
            return DiscountStatus.Active;
        }

        return DiscountStatus.Ended;
    }

    // Whether the discount is active is the caller's question, asked through StatusAt.
    public int DiscountedPrice(int originalPrice)
    {
        var discountedPrice = originalPrice * (100 - Percentage) / 100;
        return Math.Max(discountedPrice, 1);
    }

    private void Apply(
        IReadOnlyCollection<Guid> productIds,
        IReadOnlyCollection<DiscountedProduct> productsForSale,
        int percentage,
        DiscountPeriod period,
        DateTime now)
    {
        if (productIds.Count == 0)
        {
            throw new DomainException("A discount requires at least one product.");
        }
        if (productIds.Any(productId => productsForSale.All(product => product.EntityId != productId)))
        {
            throw new DomainException("A discount may only contain the author's own products for sale.");
        }
        if (percentage < 1 || percentage > 99)
        {
            throw new DomainException("A discount percentage must be a whole number from 1 to 99.");
        }
        if (period.Start < now)
        {
            throw new DomainException("A discount cannot start in the past.");
        }

        _products.Clear();
        _products.AddRange(productsForSale.Where(product => productIds.Contains(product.EntityId)));
        Percentage = percentage;
        Period = period;
    }

    private void EnsureIsAuthor(Guid authorId)
    {
        if (authorId != AuthorId)
        {
            throw new DomainException("Only the author of the discount can manage it.");
        }
    }

    private void EnsureIsScheduled(DateTime now)
    {
        if (StatusAt(now) != DiscountStatus.Scheduled)
        {
            throw new DomainException("A discount can only be changed or deleted before it starts.");
        }
    }
}
