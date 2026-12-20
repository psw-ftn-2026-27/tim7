using Shared.Domain.Jobs;
using Shared.IntegrationTests.Jobs;

namespace Shared.IntegrationTests.Seeds;

internal static class ScheduledJobSeed
{
    public static readonly ScheduledJob WaitingTeamLock;
    public static readonly ScheduledJob DueJobWhoseHandlerSucceeds;
    public static readonly ScheduledJob DueJobWhoseHandlerFails;
    public static readonly ScheduledJob FailedForGood;
    public static readonly ScheduledJob SucceededYesterday;
    public static readonly ScheduledJob SucceededEightDaysAgo;

    static ScheduledJobSeed()
    {
        WaitingTeamLock = new ScheduledJob(new JobKey("team-lock", "team-1"), DateTime.UtcNow.AddDays(1));

        DueJobWhoseHandlerSucceeds = new ScheduledJob(
            new JobKey(SucceedingTestJobHandler.JobKind, "subject-1"), DateTime.UtcNow.AddMinutes(-1));

        DueJobWhoseHandlerFails = new ScheduledJob(
            new JobKey(FailingTestJobHandler.JobKind, "subject-2"), DateTime.UtcNow.AddMinutes(-1));

        FailedForGood = new ScheduledJob(new JobKey("team-lock", "team-2"), DateTime.UtcNow.AddHours(-2));
        FailedForGood.Fail("first", DateTime.UtcNow.AddHours(-2));
        FailedForGood.Fail("second", DateTime.UtcNow.AddHours(-2).AddSeconds(30));
        FailedForGood.Fail("third", DateTime.UtcNow.AddHours(-2).AddSeconds(60));
        FailedForGood.Fail("fourth", DateTime.UtcNow.AddHours(-2).AddSeconds(90));

        SucceededYesterday = new ScheduledJob(new JobKey("team-lock", "team-3"), DateTime.UtcNow.AddDays(-1));
        SucceededYesterday.Succeed(DateTime.UtcNow.AddDays(-1));

        SucceededEightDaysAgo = new ScheduledJob(new JobKey("team-lock", "team-4"), DateTime.UtcNow.AddDays(-8));
        SucceededEightDaysAgo.Succeed(DateTime.UtcNow.AddDays(-8));
    }

    public static object[] All =>
    [
        WaitingTeamLock, DueJobWhoseHandlerSucceeds, DueJobWhoseHandlerFails,
        FailedForGood, SucceededYesterday, SucceededEightDaysAgo
    ];
}
