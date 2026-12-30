using FluentAssertions;
using Payment.Domain.Discounts;
using Payment.Domain.Promotions;
using Payment.Domain.Sales;
using Payment.Domain.Wallets;
using Xunit;

namespace Payment.Tests.Unit;

public class PromotionAdvisorTests
{
    private static readonly SalesPeriod Period = new(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30));
    private static readonly DateTime InPeriod = new(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Now = new(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);

    private readonly PromotionAdvisor _advisor = new();
    private readonly Guid _authorId = Guid.NewGuid();

    [Fact]
    public void Tour_without_a_sale_in_the_period_is_highlighted_as_the_least_sold()
    {
        var soldTour = new PromotionCandidate(Guid.NewGuid(), "Danube Quay", 40);
        var unsoldTour = new PromotionCandidate(Guid.NewGuid(), "Petrovaradin Fortress", 25);
        var wallet = new Wallet(_authorId);
        wallet.Earn(soldTour.EntityId, 40, InPeriod);
        wallet.Earn(unsoldTour.EntityId, 25, InPeriod.AddMonths(-1));

        var suggestion = _advisor.Suggest(_authorId, Period, [soldTour, unsoldTour], wallet.Transactions, [], Now);

        suggestion.LeastSoldProducts.Should().Equal(new LeastSoldProduct(unsoldTour.EntityId, unsoldTour.Name, 0, false));
        suggestion.SuggestedProducts.Should().Equal(new SuggestedProduct(unsoldTour.EntityId, unsoldTour.Name, 25, 12));
        suggestion.NoSuggestionReason.Should().BeNull();
    }

    [Fact]
    public void Least_sold_tour_with_an_overlapping_discount_is_highlighted_and_the_next_one_without_it_is_suggested()
    {
        var discountedTour = new PromotionCandidate(Guid.NewGuid(), "Petrovaradin Fortress", 30);
        var nextTour = new PromotionCandidate(Guid.NewGuid(), "Danube Quay", 40);
        var bestSoldTour = new PromotionCandidate(Guid.NewGuid(), "City Museum", 50);
        var wallet = new Wallet(_authorId);
        wallet.Earn(nextTour.EntityId, 40, InPeriod);
        wallet.Earn(bestSoldTour.EntityId, 50, InPeriod);
        wallet.Earn(bestSoldTour.EntityId, 50, InPeriod);
        var scheduledDiscount = DiscountOn(discountedTour, Now.AddDays(13));
        var endedDiscount = DiscountOn(nextTour, Now.AddDays(-5));

        var suggestion = _advisor.Suggest(
            _authorId, Period, [discountedTour, nextTour, bestSoldTour], wallet.Transactions, [scheduledDiscount, endedDiscount], Now);

        suggestion.LeastSoldProducts.Should().Equal(new LeastSoldProduct(discountedTour.EntityId, discountedTour.Name, 0, true));
        suggestion.SuggestedProducts.Should().ContainSingle(product => product.EntityId == nextTour.EntityId);
    }

    [Fact]
    public void Tours_tied_for_the_least_sold_are_suggested_together()
    {
        var firstTour = new PromotionCandidate(Guid.NewGuid(), "Danube Quay", 40);
        var secondTour = new PromotionCandidate(Guid.NewGuid(), "Petrovaradin Fortress", 30);

        var suggestion = _advisor.Suggest(_authorId, Period, [firstTour, secondTour], [], [], Now);

        suggestion.SuggestedProducts.Select(product => product.EntityId).Should().BeEquivalentTo([firstTour.EntityId, secondTour.EntityId]);
    }

    [Fact]
    public void Only_the_three_most_expensive_of_more_tied_tours_are_suggested_and_equal_prices_go_alphabetically()
    {
        var cheapestTour = new PromotionCandidate(Guid.NewGuid(), "Art Gallery", 10);
        var laterByName = new PromotionCandidate(Guid.NewGuid(), "Petrovaradin Fortress", 30);
        var earlierByName = new PromotionCandidate(Guid.NewGuid(), "Danube Quay", 30);
        var secondMostExpensive = new PromotionCandidate(Guid.NewGuid(), "Synagogue", 40);
        var mostExpensive = new PromotionCandidate(Guid.NewGuid(), "Wine Cellars", 50);

        var suggestion = _advisor.Suggest(
            _authorId, Period, [cheapestTour, laterByName, earlierByName, secondMostExpensive, mostExpensive], [], [], Now);

        suggestion.LeastSoldProducts.Should().HaveCount(5);
        suggestion.SuggestedProducts.Select(product => product.EntityId)
            .Should().Equal(mostExpensive.EntityId, secondMostExpensive.EntityId, earlierByName.EntityId);
    }

    [Fact]
    public void Without_tours_for_sale_there_is_no_suggestion_and_the_reason_is_given()
    {
        var suggestion = _advisor.Suggest(_authorId, Period, [], [], [], Now);

        suggestion.SuggestedProducts.Should().BeEmpty();
        suggestion.NoSuggestionReason.Should().Be(NoSuggestionReason.NothingForSale);
    }

    [Fact]
    public void When_every_tour_has_an_overlapping_discount_there_is_no_suggestion_and_the_reason_is_given()
    {
        var tour = new PromotionCandidate(Guid.NewGuid(), "Danube Quay", 40);

        var suggestion = _advisor.Suggest(_authorId, Period, [tour], [], [DiscountOn(tour, Now.AddDays(-1))], Now);

        suggestion.LeastSoldProducts.Should().ContainSingle(product => product.EntityId == tour.EntityId && product.HasDiscount);
        suggestion.SuggestedProducts.Should().BeEmpty();
        suggestion.NoSuggestionReason.Should().Be(NoSuggestionReason.AllProductsDiscounted);
    }

    private Discount DiscountOn(PromotionCandidate tour, DateTime start)
    {
        return new Discount(
            _authorId,
            [tour.EntityId],
            [new DiscountedProduct(tour.EntityId, DiscountedProductKind.Tour, tour.Name)],
            20,
            new DiscountPeriod(start, start.AddDays(3)),
            start);
    }
}
