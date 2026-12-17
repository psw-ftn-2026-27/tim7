using Games.Domain.Goals;

namespace Games.Application.Goals;

public interface IGoalRepository
{
    Task<Goal?> GetByIdAsync(Guid id);
    Task<List<Goal>> GetActiveByUserAsync(Guid userId);
    void Add(Goal goal);
    void Remove(Goal goal);
}
