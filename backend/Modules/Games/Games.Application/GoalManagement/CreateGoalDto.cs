using Games.Domain.Goals;

namespace Games.Application.GoalManagement;

public sealed record CreateGoalDto(GoalKind Kind, ChallengeKind? ChallengeKind, int TargetValue, DateTime Deadline);
