namespace Exploration.Application.TourExecutionBrowsing;

// CompletionPercentage is null without a completed or abandoned session, and AverageDurationInSeconds without a completed one.
// FavoriteTags come from the most frequent, and are empty without a completed session.
public sealed record TourExecutionStatisticsDto(
    int CompletedCount,
    int AbandonedCount,
    double? CompletionPercentage,
    double TotalDistanceInKilometers,
    double? AverageDurationInSeconds,
    List<string> FavoriteTags);
