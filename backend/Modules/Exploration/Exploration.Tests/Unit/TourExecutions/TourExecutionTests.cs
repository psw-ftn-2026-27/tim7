using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourExecutionTests
{
    private static TourExecution CreateActiveExecution()
    {
        return new TourExecution(WellKnownUsers.Explorer, Guid.NewGuid(), new Location(45.25, 19.85));
    }

    private static TourExecution CreateAbandonedExecution()
    {
        var execution = CreateActiveExecution();
        execution.Abandon();
        return execution;
    }

    [Fact]
    public void A_session_that_is_not_active_cannot_be_abandoned()
    {
        var execution = CreateAbandonedExecution();

        var abandon = () => execution.Abandon();

        abandon.Should().Throw<DomainException>();
    }

    [Fact]
    public void Completing_the_last_key_point_completes_the_session_and_records_the_time_it_ended()
    {
        var execution = CreateActiveExecution();
        execution.CompleteKeyPoint(Guid.NewGuid(), 2);

        execution.CompleteKeyPoint(Guid.NewGuid(), 2);

        execution.Status.Should().Be(TourExecutionStatus.Completed);
        execution.EndedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void Completing_a_key_point_updates_the_completion_percentage_of_the_tour()
    {
        var execution = CreateActiveExecution();

        execution.CompleteKeyPoint(Guid.NewGuid(), 4);

        execution.CompletionPercentage.Should().Be(25);
    }

    [Fact]
    public void A_session_that_is_not_active_does_not_accept_a_position()
    {
        var execution = CreateAbandonedExecution();

        var recordPosition = () => execution.RecordPosition(new Location(45.26, 19.86));

        recordPosition.Should().Throw<DomainException>();
    }

    [Fact]
    public void Recorded_positions_continue_the_path_in_order_after_the_start_location()
    {
        var execution = CreateActiveExecution();
        execution.RecordPosition(new Location(45.26, 19.86));

        execution.RecordPosition(new Location(45.27, 19.87));

        execution.Periods.Should().ContainSingle()
            .Which.Path.Select(point => point.Location).Should().Equal(
                new Location(45.25, 19.85), new Location(45.26, 19.86), new Location(45.27, 19.87));
    }

    [Fact]
    public void Walking_away_and_back_to_the_start_counts_the_distance_in_both_directions()
    {
        var execution = CreateActiveExecution();
        var turningPoint = new Location(45.26, 19.86);
        execution.RecordPosition(turningPoint);
        execution.RecordPosition(execution.StartLocation);

        var distance = execution.DistanceInKilometers();

        distance.Should().BeApproximately(2 * execution.StartLocation.DistanceTo(turningPoint), 0.000001);
    }

    [Fact]
    public void Duration_of_an_abandoned_session_stops_growing_when_it_is_abandoned()
    {
        var execution = CreateAbandonedExecution();

        var duration = execution.DurationUntil(execution.EndedAt!.Value.AddHours(1));

        duration.Should().Be(execution.EndedAt.Value - execution.StartedAt);
    }

    [Fact]
    public void Duration_of_a_completed_session_stops_growing_when_it_is_completed()
    {
        var execution = CreateActiveExecution();
        execution.CompleteKeyPoint(Guid.NewGuid(), 1);

        var duration = execution.DurationUntil(execution.EndedAt!.Value.AddHours(1));

        duration.Should().Be(execution.EndedAt.Value - execution.StartedAt);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void In_an_abandoned_session_exactly_the_key_points_that_were_not_completed_are_missed(bool wasCompleted, bool isMissed)
    {
        var completedKeyPointId = Guid.NewGuid();
        var execution = CreateActiveExecution();
        execution.CompleteKeyPoint(completedKeyPointId, 2);
        execution.Abandon();

        var hasMissed = execution.HasMissed(wasCompleted ? completedKeyPointId : Guid.NewGuid());

        hasMissed.Should().Be(isMissed);
    }

    [Fact]
    public void In_an_active_session_no_key_point_is_missed_yet()
    {
        var execution = CreateActiveExecution();

        var hasMissed = execution.HasMissed(Guid.NewGuid());

        hasMissed.Should().BeFalse();
    }
}
