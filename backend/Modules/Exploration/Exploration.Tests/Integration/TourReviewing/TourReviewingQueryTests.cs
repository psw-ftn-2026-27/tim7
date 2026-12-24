using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourReviewing;
using Exploration.Domain.Reviews;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourReviewing;

public class TourReviewingQueryTests : BaseIntegrationTest
{
    // The database keeps times to the microsecond, the seeds in memory to the tick.
    private static readonly TimeSpan StoredTimePrecision = TimeSpan.FromMicroseconds(1);

    public TourReviewingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task My_review_shows_the_unmet_condition_to_a_tourist_who_has_not_completed_enough_of_the_tour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var tourId = TourExecutionSeed.SecondExplorersAbandonedExecution.TourId;

        var mine = await client.GetFromJsonAsync<MyReviewDto>($"/api/exploration/tours/{tourId}/reviews/mine", JsonOptions);

        mine!.Review.Should().BeNull();
        mine.UnmetCondition.Should().Be(UnmetReviewCondition.NotEnoughKeyPointsCompleted);
    }

    [Fact]
    public async Task My_review_shows_the_existing_review_to_the_tourist_who_has_it()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SeventhExplorer, "explorer");
        var seeded = ReviewSeed.SeventhExplorersReviewOfTheFreeOldTownWalkWithImages;

        var mine = await client.GetFromJsonAsync<MyReviewDto>($"/api/exploration/tours/{seeded.TourId}/reviews/mine", JsonOptions);

        mine!.Review.Should().BeEquivalentTo(
            new ReviewDto(
                seeded.Id,
                seeded.Rating.Value,
                seeded.Comment,
                seeded.Images,
                seeded.CreatedAt,
                seeded.UpdatedAt,
                seeded.CompletionPercentage),
            options => options
                .Using<DateTime>(context => context.Subject.Should().BeCloseTo(context.Expectation, StoredTimePrecision))
                .WhenTypeIs<DateTime>());
        mine.UnmetCondition.Should().BeNull();
    }

    [Fact]
    public async Task Tour_reviews_show_the_average_rounded_to_one_decimal_the_total_and_the_count_of_every_rating()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tourId = TourSeed.PublishedMonasteries.Id;
        var seededRatings = ReviewSeed.All.Where(review => review.TourId == tourId).Select(review => review.Rating.Value).ToList();

        var tourReviews = await client.GetFromJsonAsync<TourReviewsDto>(ReviewsAddress(tourId), JsonOptions);

        tourReviews!.AverageRating.Should().Be(Math.Round(seededRatings.Average(), 1, MidpointRounding.AwayFromZero));
        tourReviews.TotalCount.Should().Be(seededRatings.Count);
        tourReviews.RatingCounts.Should().BeEquivalentTo(
            Enumerable.Range(1, 5).Select(rating => new RatingCountDto(rating, seededRatings.Count(seeded => seeded == rating))));
        tourReviews.RatingCounts.Should().Contain(ratingCount => ratingCount.Count == 0);
    }

    [Fact]
    public async Task Tour_without_reviews_has_no_average_a_total_of_zero_and_five_empty_ratings()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var tourReviews = await client.GetFromJsonAsync<TourReviewsDto>(ReviewsAddress(TourSeed.PublishedBikeRideToPetrovaradin.Id), JsonOptions);

        tourReviews!.AverageRating.Should().BeNull();
        tourReviews.TotalCount.Should().Be(0);
        tourReviews.Reviews.Should().BeEmpty();
        tourReviews.RatingCounts.Should().BeEquivalentTo(Enumerable.Range(1, 5).Select(rating => new RatingCountDto(rating, 0)));
    }

    [Theory]
    [InlineData(ReviewSortCriterion.Date, ReviewSortDirection.Ascending)]
    [InlineData(ReviewSortCriterion.Date, ReviewSortDirection.Descending)]
    [InlineData(ReviewSortCriterion.Rating, ReviewSortDirection.Ascending)]
    [InlineData(ReviewSortCriterion.Rating, ReviewSortDirection.Descending)]
    public async Task Tour_reviews_are_ordered_by_the_chosen_criterion_and_direction(ReviewSortCriterion sortBy, ReviewSortDirection direction)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tourId = TourSeed.PublishedMonasteries.Id;

        var tourReviews = await client.GetFromJsonAsync<TourReviewsDto>(
            $"{ReviewsAddress(tourId)}?sortBy={sortBy}&direction={direction}", JsonOptions);

        tourReviews!.Reviews.Select(review => review.Id).Should().BeEquivalentTo(
            ReviewSeed.All.Where(review => review.TourId == tourId).Select(review => review.Id));
        var sortKeys = tourReviews.Reviews
            .Select(review => sortBy == ReviewSortCriterion.Rating ? review.Rating : review.CreatedAt.Ticks)
            .ToList();
        sortKeys.Should().Equal(direction == ReviewSortDirection.Ascending ? sortKeys.Order() : sortKeys.OrderDescending());
    }

    [Fact]
    public async Task Tour_reviews_are_shown_from_the_newest_when_no_order_is_chosen()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var tourReviews = await client.GetFromJsonAsync<TourReviewsDto>(ReviewsAddress(TourSeed.PublishedMonasteries.Id), JsonOptions);

        tourReviews!.Reviews.Should().HaveCountGreaterThan(1)
            .And.BeInDescendingOrder(review => review.CreatedAt);
    }

    [Fact]
    public async Task Every_tour_review_carries_the_first_and_last_name_of_its_author()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var namesOfDemoExplorers = new Dictionary<Guid, string>
        {
            [DemoUsers.Explorer1] = "Jelena Nikolić",
            [DemoUsers.Explorer2] = "Stefan Ilić",
            [DemoUsers.Explorer3] = "Milica Đorđević"
        };

        var tourReviews = await client.GetFromJsonAsync<TourReviewsDto>(ReviewsAddress(TourSeed.PublishedMonasteries.Id), JsonOptions);

        tourReviews!.Reviews.Should().NotBeEmpty()
            .And.OnlyContain(review => review.AuthorName == namesOfDemoExplorers[review.TouristId]);
    }

    [Fact]
    public async Task Unpublished_tour_has_no_reviews_to_show()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(ReviewsAddress(TourSeed.FortressWalk.Id));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_view_tour_reviews()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(ReviewsAddress(TourSeed.PublishedMonasteries.Id));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static string ReviewsAddress(Guid tourId) => $"/api/exploration/tours/{tourId}/reviews";
}
