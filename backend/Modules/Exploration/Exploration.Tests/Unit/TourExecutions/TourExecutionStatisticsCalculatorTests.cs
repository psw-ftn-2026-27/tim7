using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourExecutionStatisticsCalculatorTests
{
    private readonly TourExecutionStatisticsCalculator _calculator = new();

    private static TourExecution CreateActiveExecution(Guid tourId)
    {
        return new TourExecution(WellKnownUsers.Explorer, tourId, new Location(45.25, 19.85));
    }

    private static TourExecution CreateCompletedExecution(Guid tourId)
    {
        var execution = CreateActiveExecution(tourId);
        execution.CompleteKeyPoint(Guid.NewGuid(), 1);
        return execution;
    }

    private static TourExecution CreateAbandonedExecution(Guid tourId)
    {
        var execution = CreateActiveExecution(tourId);
        execution.Abandon();
        return execution;
    }

    // A session resumed the given number of hours ago, so its last active period is that long.
    private static TourExecution CreateExecutionActiveForHours(int hours)
    {
        var execution = CreateAbandonedExecution(Guid.NewGuid());
        execution.Resume(DateTime.UtcNow.AddHours(-hours));
        return execution;
    }

    [Fact]
    public void Two_sessions_of_the_same_tour_count_as_two_and_the_percentage_is_the_share_of_completed_among_all_ended_sessions()
    {
        var tourId = Guid.NewGuid();
        var executions = new List<TourExecution>
        {
            CreateCompletedExecution(tourId),
            CreateCompletedExecution(tourId),
            CreateCompletedExecution(Guid.NewGuid()),
            CreateAbandonedExecution(tourId)
        };

        var statistics = _calculator.Calculate(executions);

        statistics.CompletedCount.Should().Be(3);
        statistics.AbandonedCount.Should().Be(1);
        statistics.CompletionPercentage.Should().Be(75);
    }

    [Fact]
    public void Total_distance_adds_up_both_completed_and_abandoned_sessions()
    {
        var completed = CreateActiveExecution(Guid.NewGuid());
        completed.RecordPosition(new Location(45.26, 19.86));
        completed.CompleteKeyPoint(Guid.NewGuid(), 1);
        var abandoned = CreateActiveExecution(Guid.NewGuid());
        abandoned.RecordPosition(new Location(45.28, 19.88));
        abandoned.Abandon();

        var statistics = _calculator.Calculate([completed, abandoned]);

        var expected = completed.StartLocation.DistanceTo(new Location(45.26, 19.86))
            + abandoned.StartLocation.DistanceTo(new Location(45.28, 19.88));
        statistics.TotalDistanceInKilometers.Should().BeApproximately(expected, 0.000001);
    }

    [Fact]
    public void Average_duration_leaves_out_abandoned_sessions()
    {
        var shorter = CreateExecutionActiveForHours(1);
        shorter.CompleteKeyPoint(Guid.NewGuid(), 1);
        var longer = CreateExecutionActiveForHours(3);
        longer.CompleteKeyPoint(Guid.NewGuid(), 1);
        var abandoned = CreateExecutionActiveForHours(8);
        abandoned.Abandon();

        var statistics = _calculator.Calculate([shorter, longer, abandoned]);

        statistics.AverageDuration.Should().BeCloseTo(TimeSpan.FromHours(2), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void Without_ended_sessions_the_counts_and_the_distance_are_zero_and_the_percentage_and_the_average_are_empty()
    {
        var statistics = _calculator.Calculate([]);

        statistics.Should().Be(new TourExecutionStatistics(0, 0, null, 0, null));
    }

    [Fact]
    public void With_only_abandoned_sessions_the_percentage_is_zero_and_the_average_is_empty()
    {
        var executions = new List<TourExecution> { CreateAbandonedExecution(Guid.NewGuid()) };

        var statistics = _calculator.Calculate(executions);

        statistics.CompletionPercentage.Should().Be(0);
        statistics.AverageDuration.Should().BeNull();
    }
}
