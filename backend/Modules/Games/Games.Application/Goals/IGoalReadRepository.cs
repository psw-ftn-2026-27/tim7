namespace Games.Application.Goals;

public interface IGoalReadRepository
{
    // Soonest deadline first.
    Task<List<GoalDto>> GetActiveByUserAsync(Guid userId);

    // Null when the goal does not exist or belongs to another user.
    Task<GoalDto?> GetByUserAsync(Guid userId, Guid id);
}
