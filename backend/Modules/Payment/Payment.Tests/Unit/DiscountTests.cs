using FluentAssertions;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class DiscountTests
{
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly Guid _tourId = Guid.NewGuid();
    private readonly DateTime _now = DateTime.UtcNow;

    [Fact]
    public void Discount_with_a_product_that_is_not_the_authors_product_for_sale_is_rejected()
    {
        var create = () => new Discount(_authorId, [Guid.NewGuid()], ProductsForSale(), 20, new DiscountPeriod(_now.AddDays(1), _now.AddDays(3)), _now);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Discount_that_has_started_cannot_be_changed()
    {
        var discount = DiscountStartingTomorrow();

        var change = () => discount.Change(_authorId, [_tourId], ProductsForSale(), 30, new DiscountPeriod(_now.AddDays(3), _now.AddDays(5)), _now.AddDays(2));

        change.Should().Throw<DomainException>();
        discount.Percentage.Should().Be(20);
    }

    [Fact]
    public void Discount_that_has_started_cannot_be_deleted()
    {
        var discount = DiscountStartingTomorrow();

        var delete = () => discount.EnsureCanBeDeleted(_authorId, _now.AddDays(2));

        delete.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void Discount_that_is_not_active_cannot_be_ended_early(int daysFromNow)
    {
        var discount = DiscountStartingTomorrow();

        var endEarly = () => discount.EndEarly(_authorId, _now.AddDays(daysFromNow));

        endEarly.Should().Throw<DomainException>();
    }

    [Fact]
    public void Active_discount_ended_early_is_ended()
    {
        var discount = DiscountStartingTomorrow();
        var endedAt = _now.AddDays(2);

        discount.EndEarly(_authorId, endedAt);

        discount.StatusAt(endedAt).Should().Be(DiscountStatus.Ended);
        discount.Period.End.Should().Be(endedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void Discount_that_has_not_ended_has_no_statistics(int daysFromNow)
    {
        var discount = DiscountStartingTomorrow();

        var statisticsPeriods = () => discount.StatisticsPeriods(_authorId, _now.AddDays(daysFromNow));

        statisticsPeriods.Should().Throw<DomainException>();
    }

    [Fact]
    public void Statistics_of_an_ended_discount_are_not_shown_to_another_author()
    {
        var discount = DiscountStartingTomorrow();

        var statisticsPeriods = () => discount.StatisticsPeriods(Guid.NewGuid(), _now.AddDays(5));

        statisticsPeriods.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(15, 99, 84)]
    [InlineData(20, 100, 80)]
    [InlineData(99, 150, 1)]
    [InlineData(50, 1, 1)]
    public void Discounted_price_is_the_original_price_reduced_by_the_percentage_rounded_down_and_at_least_one(int percentage, int originalPrice, int expectedPrice)
    {
        var discount = new Discount(_authorId, [_tourId], ProductsForSale(), percentage, new DiscountPeriod(_now.AddDays(1), _now.AddDays(4)), _now);

        var discountedPrice = discount.DiscountedPrice(originalPrice);

        discountedPrice.Should().Be(expectedPrice);
    }

    private Discount DiscountStartingTomorrow()
    {
        return new Discount(_authorId, [_tourId], ProductsForSale(), 20, new DiscountPeriod(_now.AddDays(1), _now.AddDays(4)), _now);
    }

    private List<DiscountedProduct> ProductsForSale()
    {
        return [new DiscountedProduct(_tourId, DiscountedProductKind.Tour, "Petrovaradin Fortress")];
    }
}
