using FluentAssertions;
using Payment.Domain.Carts;
using Payment.Domain.Discounts;
using Xunit;

namespace Payment.Tests.Unit;

public class DiscountPricingTests
{
    private readonly DiscountPricing _pricing = new();
    private readonly Guid _tourId = Guid.NewGuid();
    private readonly DateTime _start = DateTime.UtcNow.AddDays(1);

    [Theory]
    [InlineData(-1, 100)]
    [InlineData(1, 80)]
    [InlineData(5, 100)]
    public void Start_of_a_discount_lowers_the_prices_of_its_tours_in_carts_only_while_it_is_active(int daysAfterStart, int expectedPrice)
    {
        var discount = DiscountOnTour();
        var cart = CartWithTour(discountedPrice: null);

        _pricing.Start(discount, [cart], _start.AddDays(daysAfterStart));

        cart.TotalPrice().Should().Be(expectedPrice);
    }

    [Theory]
    [InlineData(1, 80)]
    [InlineData(5, 100)]
    public void End_of_a_discount_restores_the_original_prices_of_its_tours_in_carts_only_once_it_is_no_longer_active(int daysAfterStart, int expectedPrice)
    {
        var discount = DiscountOnTour();
        var cart = CartWithTour(discountedPrice: 80);

        _pricing.End(discount, [cart], _start.AddDays(daysAfterStart));

        cart.TotalPrice().Should().Be(expectedPrice);
    }

    // Lasts from the start for three days, so one day after the start it is active and five days after it has ended.
    private Discount DiscountOnTour()
    {
        return new Discount(
            Guid.NewGuid(),
            [_tourId],
            [new DiscountedProduct(_tourId, DiscountedProductKind.Tour, "Tour")],
            20,
            new DiscountPeriod(_start, _start.AddDays(3)),
            DateTime.UtcNow);
    }

    private ShoppingCart CartWithTour(int? discountedPrice)
    {
        var cart = new ShoppingCart(Guid.NewGuid());
        cart.AddItem(_tourId, "Tour", 100, discountedPrice, Guid.NewGuid());
        return cart;
    }
}
