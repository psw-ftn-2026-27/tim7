using Exploration.Domain.Reviews;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Reviews;

public class TourReviewerTests
{
    private const int KeyPointCount = 20;

    private readonly TourReviewer _reviewer = new();

    private static Tour CreatePublishedTour(TourPrice price)
    {
        var tour = new Tour(WellKnownUsers.SecondExplorer, "Šetnja tvrđavom", new string('o', 100), TourDifficulty.Easy, ["istorija"], new RecommendedGroupSize(2, 6));
        tour.AddTransportTime(TransportMode.Walking, 120);
        tour.AddKeyPoint("Prva", "Opis tačke.", "/images/exploration/tacka.jpg", new Location(45.25, 19.86), null, true);
        tour.AddKeyPoint("Druga", "Opis tačke.", "/images/exploration/tacka.jpg", new Location(45.26, 19.87), null, false);
        tour.Publish(price);
        return tour;
    }

    private static TourExecution CreateExecution(Tour tour, int completedKeyPoints)
    {
        var execution = new TourExecution(WellKnownUsers.Explorer, tour.Id, new Location(45.25, 19.85));
        for (var completed = 0; completed < completedKeyPoints; completed++)
        {
            execution.CompleteKeyPoint(Guid.NewGuid(), KeyPointCount);
        }
        return execution;
    }

    private Review WriteReview(Tour tour, bool hasPurchased, List<TourExecution> executions)
    {
        return _reviewer.Write(WellKnownUsers.Explorer, tour, hasPurchased, executions, null, new Rating(4), "Lepa tura.", [], DateTime.UtcNow);
    }

    [Fact]
    public void Paid_tour_the_tourist_has_not_purchased_cannot_be_reviewed()
    {
        var tour = CreatePublishedTour(new TourPrice(false, 50m));

        var unmetCondition = _reviewer.FindUnmetCondition(tour, false, [], DateTime.UtcNow);

        unmetCondition.Should().Be(UnmetReviewCondition.TourNotPurchased);
    }

    [Fact]
    public void Tourist_whose_purchase_ended_after_walking_the_tour_can_still_review_it()
    {
        var tour = CreatePublishedTour(new TourPrice(false, 50m));
        var executions = new List<TourExecution> { CreateExecution(tour, 10) };

        var write = () => WriteReview(tour, false, executions);

        write.Should().NotThrow();
    }

    [Theory]
    [InlineData(7, UnmetReviewCondition.NotEnoughKeyPointsCompleted)]
    [InlineData(8, null)]
    public void Exactly_35_percent_of_completed_key_points_is_not_enough_for_a_review_and_more_than_35_percent_is(int completedKeyPoints, UnmetReviewCondition? expected)
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var executions = new List<TourExecution> { CreateExecution(tour, completedKeyPoints) };

        var unmetCondition = _reviewer.FindUnmetCondition(tour, false, executions, DateTime.UtcNow);

        unmetCondition.Should().Be(expected);
    }

    [Fact]
    public void The_35_percent_condition_is_met_when_an_older_session_meets_it_and_the_latest_one_does_not()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var olderExecution = CreateExecution(tour, 10);
        olderExecution.Abandon();
        var latestExecution = CreateExecution(tour, 1);

        var write = () => WriteReview(tour, false, [olderExecution, latestExecution]);

        write.Should().NotThrow();
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(1, UnmetReviewCondition.LastActivityTooLongAgo)]
    public void Exactly_7_days_since_the_last_activity_on_the_latest_session_is_still_enough_for_a_review_and_any_longer_is_not(long extraTicks, UnmetReviewCondition? expected)
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var execution = CreateExecution(tour, 10);
        var now = execution.LastActivityAt.AddDays(7).AddTicks(extraTicks);

        var unmetCondition = _reviewer.FindUnmetCondition(tour, false, [execution], now);

        unmetCondition.Should().Be(expected);
    }

    [Fact]
    public void Review_is_rejected_when_more_than_7_days_passed_since_the_last_activity_on_the_latest_session_of_the_tour()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var execution = CreateExecution(tour, 10);

        var write = () => _reviewer.Write(WellKnownUsers.Explorer, tour, false, [execution], null, new Rating(4), "Lepa tura.", [], execution.LastActivityAt.AddDays(8));

        write.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_second_review_of_the_same_tour_is_rejected()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var executions = new List<TourExecution> { CreateExecution(tour, 10) };
        var existingReview = new Review(WellKnownUsers.Explorer, tour.Id, new Rating(3), "Prva recenzija.", [], 50);

        var write = () => _reviewer.Write(WellKnownUsers.Explorer, tour, false, executions, existingReview, new Rating(4), "Druga recenzija.", [], DateTime.UtcNow);

        write.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_new_review_records_the_highest_completion_percentage_of_all_sessions_of_the_tour()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var lowerExecution = CreateExecution(tour, 8);
        lowerExecution.Abandon();
        var highestExecution = CreateExecution(tour, 15);
        highestExecution.Abandon();
        var latestExecution = CreateExecution(tour, 10);

        var review = WriteReview(tour, false, [lowerExecution, highestExecution, latestExecution]);

        review.CompletionPercentage.Should().Be(75);
    }

    [Fact]
    public void Editing_a_review_is_rejected_when_the_tourist_no_longer_meets_a_condition()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var executions = new List<TourExecution> { CreateExecution(tour, 1) };
        var review = new Review(WellKnownUsers.Explorer, tour.Id, new Rating(3), "Prva recenzija.", [], 50);

        var edit = () => _reviewer.Edit(review, tour, false, executions, new Rating(5), "Izmenjena recenzija.", null, DateTime.UtcNow);

        edit.Should().Throw<DomainException>();
    }
}
