using Games.Domain.Goals;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class GoalSeed
{
    public static readonly Goal ExplorerXpGoal;
    public static readonly Goal ExplorerQuizGoal;
    public static readonly Goal ExplorerExpiredGoal;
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
        SecondExplorerFirstOfFiveGoals,
        SecondExplorerSecondOfFiveGoals,
        SecondExplorerThirdOfFiveGoals,
        SecondExplorerFourthOfFiveGoals,
        SecondExplorerFifthOfFiveGoals
    ];
}
