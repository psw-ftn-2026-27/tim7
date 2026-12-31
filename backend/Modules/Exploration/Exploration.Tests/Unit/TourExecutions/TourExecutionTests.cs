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

    [Fact]
    public void A_resumed_session_is_active_again_in_a_new_period_without_a_position_and_keeps_its_progress_and_path()
    {
        var keyPointId = Guid.NewGuid();
        var execution = CreateActiveExecution();
        execution.RecordPosition(new Location(45.26, 19.86));
        execution.CompleteKeyPoint(keyPointId, 4);
        execution.Abandon();
        var completedAt = execution.KeyPointCompletions[0].CompletedAt;
        var resumedAt = execution.EndedAt!.Value.AddDays(1);

        execution.Resume(resumedAt);

        execution.Status.Should().Be(TourExecutionStatus.Active);
        execution.EndedAt.Should().BeNull();
        execution.LastActivityAt.Should().Be(resumedAt);
        execution.KeyPointCompletions.Should().Equal(new KeyPointCompletion(keyPointId, completedAt));
        execution.CompletionPercentage.Should().Be(25);
        execution.Periods.Should().HaveCount(2);
        execution.Periods[0].Path.Select(point => point.Location).Should().Equal(
            new Location(45.25, 19.85), new Location(45.26, 19.86));
        execution.Periods[1].StartedAt.Should().Be(resumedAt);
        execution.Periods[1].EndedAt.Should().BeNull();
        execution.Periods[1].Path.Should().BeEmpty();
    }

    [Fact]
    public void An_active_session_cannot_be_resumed()
    {
        var execution = CreateActiveExecution();

        var resume = () => execution.Resume(DateTime.UtcNow);

        resume.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_completed_session_cannot_be_resumed()
    {
        var execution = CreateActiveExecution();
        execution.CompleteKeyPoint(Guid.NewGuid(), 1);

        var resume = () => execution.Resume(DateTime.UtcNow);

        resume.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_session_can_be_resumed_exactly_seven_days_after_its_last_activity()
    {
        var execution = CreateAbandonedExecution();

        execution.Resume(execution.LastActivityAt.AddDays(7));

        execution.Status.Should().Be(TourExecutionStatus.Active);
    }

    [Fact]
    public void A_session_cannot_be_resumed_later_than_seven_days_after_its_last_activity()
    {
        var execution = CreateAbandonedExecution();

        var resume = () => execution.Resume(execution.LastActivityAt.AddDays(7).AddTicks(1));

        resume.Should().Throw<DomainException>();
    }

    [Fact]
    public void The_pause_before_resuming_does_not_count_in_the_duration()
    {
        var execution = CreateAbandonedExecution();
        var durationBeforePause = execution.EndedAt!.Value - execution.StartedAt;
        var resumedAt = execution.EndedAt.Value.AddDays(1);
        execution.Resume(resumedAt);

        var duration = execution.DurationUntil(resumedAt.AddHours(1));

        duration.Should().Be(durationBeforePause + TimeSpan.FromHours(1));
    }

    [Fact]
    public void The_gap_between_the_last_position_before_the_pause_and_the_first_one_after_it_does_not_count_in_the_distance()
    {
        var lastBeforePause = new Location(45.26, 19.86);
        var firstAfterPause = new Location(45.30, 19.90);
        var lastAfterPause = new Location(45.31, 19.91);
        var execution = CreateActiveExecution();
        execution.RecordPosition(lastBeforePause);
        execution.Abandon();
        execution.Resume(DateTime.UtcNow);
        execution.RecordPosition(firstAfterPause);
        execution.RecordPosition(lastAfterPause);

        var distance = execution.DistanceInKilometers();

        distance.Should().BeApproximately(
            execution.StartLocation.DistanceTo(lastBeforePause) + firstAfterPause.DistanceTo(lastAfterPause), 0.000001);
    }
}
