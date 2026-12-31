namespace Exploration.Domain.TourExecutions;

// The statistics look at many sessions of one tourist, so the rules live here and not in one TourExecution.
public sealed class TourExecutionStatisticsCalculator
{
    // The caller passes only completed and abandoned sessions. Two sessions of the same tour count as two.
    public TourExecutionStatistics Calculate(IReadOnlyList<TourExecution> executions)
    {
        var completed = executions.Where(execution => execution.Status == TourExecutionStatus.Completed).ToList();
        var abandonedCount = executions.Count(execution => execution.Status == TourExecutionStatus.Abandoned);
        var endedCount = completed.Count + abandonedCount;

        double? completionPercentage = endedCount == 0 ? null : completed.Count * 100.0 / endedCount;
        TimeSpan? averageDuration = completed.Count == 0
            ? null
            : TimeSpan.FromSeconds(completed.Average(execution => execution.DurationUntil(execution.EndedAt!.Value).TotalSeconds));

        return new TourExecutionStatistics(
            completed.Count,
            abandonedCount,
            completionPercentage,
            executions.Sum(execution => execution.DistanceInKilometers()),
            averageDuration);
    }
}
