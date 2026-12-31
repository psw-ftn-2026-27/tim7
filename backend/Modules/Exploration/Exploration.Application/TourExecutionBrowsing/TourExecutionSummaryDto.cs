using Exploration.Domain.TourExecutions;

namespace Exploration.Application.TourExecutionBrowsing;

// CanBeResumed leaves out the purchase and another active session; those are checked only when the tourist resumes.
public sealed record TourExecutionSummaryDto(
    Guid Id,
    string TourName,
    TourExecutionStatus Status,
    DateTime StartedAt,
    double DurationInSeconds,
    double CompletionPercentage,
    bool CanBeResumed);
