using Games.Application.GoalManagement;
using Shared.Infrastructure.Jobs;

namespace Games.Infrastructure.Jobs;

internal sealed class GoalExpiryJobHandler : IJobHandler
{
    private readonly GoalManagementService _goalService;

    public GoalExpiryJobHandler(GoalManagementService goalService)
    {
        _goalService = goalService;
    }

    public string Kind => GoalExpiryScheduler.Kind;

    public Task HandleAsync(string subjectId)
    {
        return _goalService.ExpireAsync(Guid.Parse(subjectId));
    }
}
