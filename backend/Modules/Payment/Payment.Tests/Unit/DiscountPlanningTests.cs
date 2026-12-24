using FluentAssertions;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class DiscountPlanningTests
{
    private readonly DiscountPlanning _planning = new();
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly Guid _tourId = Guid.NewGuid();
    private readonly DateTime _now = DateTime.UtcNow;

    [Fact]
    public void Same_product_cannot_be_in_two_discounts_with_overlapping_periods()
    {
        var existing = DiscountOfTour(new DiscountPeriod(_now.AddDays(1), _now.AddDays(5)));

        var create = () => _planning.Create(_authorId, [_tourId], ProductsForSale(), 20, new DiscountPeriod(_now.AddDays(4), _now.AddDays(8)), [existing], _now);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Discount_that_starts_exactly_when_the_previous_one_ends_is_allowed()
    {
        var existing = DiscountOfTour(new DiscountPeriod(_now.AddDays(1), _now.AddDays(5)));

        var discount = _planning.Create(_authorId, [_tourId], ProductsForSale(), 20, new DiscountPeriod(_now.AddDays(5), _now.AddDays(8)), [existing], _now);

        discount.Products.Should().ContainSingle(product => product.EntityId == _tourId);
    }

    private Discount DiscountOfTour(DiscountPeriod period)
    {
        return new Discount(_authorId, [_tourId], ProductsForSale(), 10, period, _now);
    }

    private List<DiscountedProduct> ProductsForSale()
    {
        return [new DiscountedProduct(_tourId, DiscountedProductKind.Tour, "Petrovaradin Fortress")];
    }
}
