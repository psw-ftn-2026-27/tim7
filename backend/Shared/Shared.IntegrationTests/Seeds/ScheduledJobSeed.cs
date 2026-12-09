using Shared.Domain.Jobs;
using Shared.IntegrationTests.Jobs;

namespace Shared.IntegrationTests.Seeds;

internal static class ScheduledJobSeed
{
    public static readonly ScheduledJob WaitingTeamLock;
    public static readonly ScheduledJob DueJobWhoseHandlerSucceeds;
    public static readonly ScheduledJob DueJobWhoseHandlerFails;

    static ScheduledJobSeed()
    {
        WaitingTeamLock = new ScheduledJob(new JobKey("team-lock", "team-1"), DateTime.UtcNow.AddDays(1));

        DueJobWhoseHandlerSucceeds = new ScheduledJob(
            new JobKey(SucceedingTestJobHandler.JobKind, "subject-1"), DateTime.UtcNow.AddMinutes(-1));

        DueJobWhoseHandlerFails = new ScheduledJob(
            new JobKey(FailingTestJobHandler.JobKind, "subject-2"), DateTime.UtcNow.AddMinutes(-1));
    }

    public static object[] All => [WaitingTeamLock, DueJobWhoseHandlerSucceeds, DueJobWhoseHandlerFails];
}
