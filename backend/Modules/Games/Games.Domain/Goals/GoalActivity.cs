namespace Games.Domain.Goals;

// Something a user has just done that a goal may count: XP earned, a challenge solved, a treasure hunt completed.
public sealed record GoalActivity
{
    public GoalType Type { get; }
    public int Amount { get; }
    public DateTime OccurredAt { get; }

    private GoalActivity(GoalType type, int amount, DateTime occurredAt)
    {
        Type = type;
        Amount = amount;
        OccurredAt = occurredAt;
    }

    public static GoalActivity XpEarned(int amount, DateTime occurredAt)
    {
        return new GoalActivity(new GoalType(GoalKind.Xp, null), amount, occurredAt);
    }

    public static GoalActivity ChallengeSolved(ChallengeKind challengeKind, DateTime occurredAt)
    {
        return new GoalActivity(new GoalType(GoalKind.Challenges, challengeKind), 1, occurredAt);
    }

    public static GoalActivity TreasureHuntCompleted(DateTime occurredAt)
    {
        return new GoalActivity(new GoalType(GoalKind.TreasureHunts, null), 1, occurredAt);
    }
}
