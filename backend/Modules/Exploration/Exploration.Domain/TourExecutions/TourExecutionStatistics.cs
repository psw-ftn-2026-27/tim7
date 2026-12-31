namespace Exploration.Domain.TourExecutions;

// What a tourist has achieved over all of their ended sessions. It is derived on every read and never stored.
// The percentage is null without an ended session, and the average duration without a completed one.
public sealed record TourExecutionStatistics
{
    public int CompletedCount { get; }
    public int AbandonedCount { get; }
    public double? CompletionPercentage { get; }
    public double TotalDistanceInKilometers { get; }
    public TimeSpan? AverageDuration { get; }

    public TourExecutionStatistics(int completedCount, int abandonedCount, double? completionPercentage, double totalDistanceInKilometers, TimeSpan? averageDuration)
    {
        CompletedCount = completedCount;
        AbandonedCount = abandonedCount;
        CompletionPercentage = completionPercentage;
        TotalDistanceInKilometers = totalDistanceInKilometers;
        AverageDuration = averageDuration;
    }
}
