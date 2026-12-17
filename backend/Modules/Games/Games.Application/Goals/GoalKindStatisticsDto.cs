using Games.Domain.Goals;

namespace Games.Application.Goals;

// FulfilledPercent is null when the user has no fulfilled or expired goal of this kind.
public sealed record GoalKindStatisticsDto(GoalKind Kind, double? FulfilledPercent);
