using Games.Application.Goals;
using Games.Domain.Goals;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Goals;

internal sealed class GoalReadRepository : IGoalReadRepository
{
    private readonly GamesDbContext _dbContext;

    public GoalReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<GoalDto>> GetActiveByUserAsync(Guid userId)
    {
        return _dbContext.Goals
            .Where(goal => goal.UserId == userId && goal.Status == GoalStatus.Active)
            .OrderBy(goal => goal.Deadline)
            .Select(goal => new GoalDto(
                goal.Id, goal.Type.Kind, goal.Type.ChallengeKind, goal.TargetValue, goal.Deadline, goal.CreatedAt))
            .ToListAsync();
    }

    public Task<GoalDto?> GetByUserAsync(Guid userId, Guid id)
    {
        return _dbContext.Goals
            .Where(goal => goal.Id == id && goal.UserId == userId)
            .Select(goal => new GoalDto(
                goal.Id, goal.Type.Kind, goal.Type.ChallengeKind, goal.TargetValue, goal.Deadline, goal.CreatedAt))
            .FirstOrDefaultAsync();
    }
}
