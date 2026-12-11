using Games.Domain.Goals;

namespace Games.Application.Goals;

// A goal that has ended: Status tells whether it was fulfilled or expired, FulfilledAt is set only for a fulfilled one.
public sealed record GoalHistoryItemDto(
    Guid Id,
    GoalKind Kind,
    ChallengeKind? ChallengeKind,
    int TargetValue,
    DateTime Deadline,
    GoalStatus Status,
    DateTime? FulfilledAt);
