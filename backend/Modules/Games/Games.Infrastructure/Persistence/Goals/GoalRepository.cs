using Games.Application.Goals;
using Games.Domain.Goals;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Goals;

internal sealed class GoalRepository : IGoalRepository
{
    private readonly GamesDbContext _dbContext;

    public GoalRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Goal?> GetByIdAsync(Guid id)
    {
        return _dbContext.Goals.FirstOrDefaultAsync(goal => goal.Id == id);
    }

    public Task<List<Goal>> GetActiveByUserAsync(Guid userId)
    {
        return _dbContext.Goals
            .Where(goal => goal.UserId == userId && goal.Status == GoalStatus.Active)
            .ToListAsync();
    }

    public void Add(Goal goal)
    {
        _dbContext.Goals.Add(goal);
    }

    public void Remove(Goal goal)
    {
        _dbContext.Goals.Remove(goal);
    }
}
