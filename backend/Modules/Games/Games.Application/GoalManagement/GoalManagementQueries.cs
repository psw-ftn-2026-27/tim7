using Games.Application.Goals;
using Shared.Domain.Exceptions;

namespace Games.Application.GoalManagement;

public sealed class GoalManagementQueries
{
    private readonly IGoalReadRepository _goalReadRepository;

    public GoalManagementQueries(IGoalReadRepository goalReadRepository)
    {
        _goalReadRepository = goalReadRepository;
    }

    public Task<List<GoalDto>> GetActiveGoalsAsync(Guid userId)
    {
        return _goalReadRepository.GetActiveByUserAsync(userId);
    }

    public async Task<GoalDto> GetGoalAsync(Guid userId, Guid id)
    {
        var goal = await _goalReadRepository.GetByUserAsync(userId, id);
        if (goal is null)
        {
            throw new NotFoundException($"Goal {id} does not exist.");
        }
        return goal;
    }
}
