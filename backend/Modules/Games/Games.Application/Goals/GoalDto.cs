using Games.Domain.Goals;

namespace Games.Application.Goals;

public sealed record GoalDto(
    Guid Id,
    GoalKind Kind,
    ChallengeKind? ChallengeKind,
    int TargetValue,
    int Progress,
    DateTime Deadline,
    DateTime CreatedAt);
