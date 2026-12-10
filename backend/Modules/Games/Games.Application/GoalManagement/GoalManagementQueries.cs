using Games.Application.Goals;
using Shared.Domain;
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

    public Task<PageResult<GoalHistoryItemDto>> GetGoalHistoryAsync(Guid userId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);
        return _goalReadRepository.GetHistoryAsync(userId, page, pageSize);
    }

    public Task<GoalStatisticsDto> GetGoalStatisticsAsync(Guid userId)
    {
        return _goalReadRepository.GetStatisticsAsync(userId);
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
