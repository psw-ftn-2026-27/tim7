using Games.Application.GoalManagement;
using Shared.Infrastructure.Jobs;

namespace Games.Infrastructure.Jobs;

internal sealed class GoalExpiryScheduler : IGoalExpiryScheduler
{
    public const string Kind = "games-goal-expiry";

    private readonly JobScheduler _jobScheduler;

    public GoalExpiryScheduler(JobScheduler jobScheduler)
    {
        _jobScheduler = jobScheduler;
    }

    public Task ScheduleExpiryAsync(Guid goalId, DateTime deadline)
    {
        return _jobScheduler.ScheduleAsync(Kind, goalId.ToString(), deadline);
    }

    public Task CancelExpiryAsync(Guid goalId)
    {
        return _jobScheduler.CancelAsync(Kind, goalId.ToString());
    }
}
