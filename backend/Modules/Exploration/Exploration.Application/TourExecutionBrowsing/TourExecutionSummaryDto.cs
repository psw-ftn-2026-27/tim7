using Exploration.Domain.TourExecutions;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed record TourExecutionSummaryDto(
    Guid Id,
    string TourName,
    TourExecutionStatus Status,
    DateTime StartedAt,
    double DurationInSeconds,
    double CompletionPercentage);
