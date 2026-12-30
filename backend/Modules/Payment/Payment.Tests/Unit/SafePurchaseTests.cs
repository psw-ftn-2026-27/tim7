using FluentAssertions;
using Payment.Domain.SafePurchases;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class SafePurchaseTests
{
    private static readonly DateTime BoughtAt = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(100, 30)]
    [InlineData(5, 2)]
    [InlineData(1, 1)]
    public void Minimum_price_is_30_percent_of_the_full_price_in_whole_EC_and_at_least_1_EC(int fullPrice, int expectedMinimumPrice)
    {
        var purchase = PurchaseFor(fullPrice);

        purchase.MinimumPrice.Should().Be(expectedMinimumPrice);
    }

    [Fact]
    public void Price_that_falls_exactly_between_two_whole_amounts_is_rounded_up()
    {
        var purchase = PurchaseFor(9);

        var price = purchase.PriceFor(1m / 12);

        price.Should().Be(4);
    }

    [Fact]
    public void Concluded_safe_purchase_cannot_be_concluded_again()
    {
        var purchase = PurchaseFor(100);
        purchase.Abandon(0.5m, BoughtAt.AddDays(1));

        var concludeAgain = () => purchase.Conclude(1, BoughtAt.AddDays(2));

        concludeAgain.Should().Throw<DomainException>();
        purchase.Outcome.Should().Be(SafePurchaseOutcome.Abandoned);
        purchase.FinalPrice.Should().Be(65);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(0.5, 14)]
    public void Purchase_of_a_fully_completed_tour_or_after_the_deadline_cannot_be_abandoned(double completedShare, int daysAfterPurchase)
    {
        var purchase = PurchaseFor(100);

        var abandon = () => purchase.Abandon((decimal)completedShare, BoughtAt.AddDays(daysAfterPurchase));

        abandon.Should().Throw<DomainException>();
        purchase.Outcome.Should().BeNull();
    }

    [Fact]
    public void Purchase_of_an_unfinished_tour_cannot_be_concluded_before_the_deadline()
    {
        var purchase = PurchaseFor(100);

        var conclude = () => purchase.Conclude(0.5m, BoughtAt.AddDays(13));

        conclude.Should().Throw<DomainException>();
        purchase.Outcome.Should().BeNull();
    }

    [Theory]
    [InlineData(1, SafePurchaseOutcome.Completed, true)]
    [InlineData(0.5, SafePurchaseOutcome.Expired, false)]
    public void Purchase_concluded_after_the_deadline_keeps_access_only_when_the_whole_tour_was_completed(double completedShare, SafePurchaseOutcome expectedOutcome, bool expectedAccess)
    {
        var purchase = PurchaseFor(100);

        purchase.Conclude((decimal)completedShare, BoughtAt.AddDays(15));

        purchase.Outcome.Should().Be(expectedOutcome);
        purchase.GivesAccess().Should().Be(expectedAccess);
    }

    [Theory]
    [InlineData(13, 13)]
    [InlineData(14, 14)]
    [InlineData(20, 14)]
    public void Key_points_count_only_up_to_the_deadline_even_when_the_purchase_is_concluded_later(int daysAfterPurchase, int expectedCutoffInDays)
    {
        var purchase = PurchaseFor(100);

        var cutoff = purchase.ProgressCutoff(BoughtAt.AddDays(daysAfterPurchase));

        cutoff.Should().Be(BoughtAt.AddDays(expectedCutoffInDays));
    }

    private static SafePurchase PurchaseFor(int fullPrice)
    {
        return new SafePurchase(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), fullPrice, BoughtAt);
    }
}
