using Games.Domain.Goals;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class GoalSeed
{
    public static readonly Goal ExplorerXpGoal;
    public static readonly Goal ExplorerQuizGoal;
    public static readonly Goal ExplorerExpiredGoal;
    public static readonly Goal SecondExplorerSocialGoal;
    public static readonly Goal ExplorerQuizGoalOneAwayFromTarget;
    public static readonly Goal ExplorerXpGoalWithProgress;
    public static readonly Goal ExplorerFulfilledXpGoal;
    public static readonly Goal ExplorerFulfilledQuizGoal;
    public static readonly Goal ExplorerExpiredXpGoal;
    public static readonly Goal SecondExplorerLocationGoal;
    public static readonly Goal SecondExplorerFirstOfFiveGoals;
    public static readonly Goal SecondExplorerSecondOfFiveGoals;
    public static readonly Goal SecondExplorerThirdOfFiveGoals;
    public static readonly Goal SecondExplorerFourthOfFiveGoals;
    public static readonly Goal SecondExplorerFifthOfFiveGoals;

    static GoalSeed()
    {
        var now = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var deadline = new DateTime(2099, 1, 1, 10, 0, 0, DateTimeKind.Utc);

        ExplorerXpGoal = new Goal(WellKnownUsers.Explorer, new GoalType(GoalKind.Xp, null), 500, deadline, now);
        ExplorerQuizGoal = new Goal(WellKnownUsers.Explorer, new GoalType(GoalKind.Challenges, ChallengeKind.Quiz), 3, deadline, now);
        ExplorerExpiredGoal = new Goal(WellKnownUsers.Explorer, new GoalType(GoalKind.TreasureHunts, null), 2, deadline, now);
        ExplorerExpiredGoal.Expire(deadline);

        SecondExplorerSocialGoal = new Goal(WellKnownUsers.SecondExplorer, new GoalType(GoalKind.Challenges, ChallengeKind.Social), 3, deadline, now);

        ExplorerQuizGoalOneAwayFromTarget = new Goal(WellKnownUsers.Explorer, new GoalType(GoalKind.Challenges, ChallengeKind.Quiz), 2, deadline, now);
        ExplorerQuizGoalOneAwayFromTarget.RecordActivity(GoalActivity.ChallengeSolved(ChallengeKind.Quiz, now.AddDays(1)));

        ExplorerXpGoalWithProgress = new Goal(WellKnownUsers.Explorer, new GoalType(GoalKind.Xp, null), 1000, deadline, now);
        ExplorerXpGoalWithProgress.RecordActivity(GoalActivity.XpEarned(200, now.AddDays(1)));

        ExplorerFulfilledXpGoal = new Goal(WellKnownUsers.Explorer, new GoalType(GoalKind.Xp, null), 100, deadline, now);
        ExplorerFulfilledXpGoal.RecordActivity(GoalActivity.XpEarned(100, now.AddDays(2)));

        ExplorerFulfilledQuizGoal = new Goal(WellKnownUsers.Explorer, new GoalType(GoalKind.Challenges, ChallengeKind.Quiz), 1, deadline, now);
        ExplorerFulfilledQuizGoal.RecordActivity(GoalActivity.ChallengeSolved(ChallengeKind.Quiz, now.AddDays(4)));

        var earlier = new DateTime(2026, 10, 1, 10, 0, 0, DateTimeKind.Utc);
        var earlierDeadline = new DateTime(2026, 10, 15, 10, 0, 0, DateTimeKind.Utc);
        ExplorerExpiredXpGoal = new Goal(WellKnownUsers.Explorer, new GoalType(GoalKind.Xp, null), 5000, earlierDeadline, earlier);
        ExplorerExpiredXpGoal.Expire(earlierDeadline);

        SecondExplorerLocationGoal = new Goal(WellKnownUsers.SecondExplorer, new GoalType(GoalKind.Challenges, ChallengeKind.Location), 3, deadline, now);

        SecondExplorerFirstOfFiveGoals = new Goal(WellKnownUsers.SecondExplorer, new GoalType(GoalKind.Xp, null), 100, deadline, now);
        SecondExplorerSecondOfFiveGoals = new Goal(WellKnownUsers.SecondExplorer, new GoalType(GoalKind.Xp, null), 200, deadline, now);
        SecondExplorerThirdOfFiveGoals = new Goal(WellKnownUsers.SecondExplorer, new GoalType(GoalKind.Xp, null), 300, deadline, now);
        SecondExplorerFourthOfFiveGoals = new Goal(WellKnownUsers.SecondExplorer, new GoalType(GoalKind.Xp, null), 400, deadline, now);
        SecondExplorerFifthOfFiveGoals = new Goal(WellKnownUsers.SecondExplorer, new GoalType(GoalKind.Xp, null), 500, deadline, now);
    }

    public static Goal[] All =>
    [
        ExplorerXpGoal,
        ExplorerQuizGoal,
        ExplorerExpiredGoal,
        SecondExplorerSocialGoal,
        ExplorerQuizGoalOneAwayFromTarget,
        ExplorerXpGoalWithProgress,
        ExplorerFulfilledXpGoal,
        ExplorerFulfilledQuizGoal,
        ExplorerExpiredXpGoal,
        SecondExplorerLocationGoal,
        SecondExplorerFirstOfFiveGoals,
        SecondExplorerSecondOfFiveGoals,
        SecondExplorerThirdOfFiveGoals,
        SecondExplorerFourthOfFiveGoals,
        SecondExplorerFifthOfFiveGoals
    ];
}
