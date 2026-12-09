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
}
