using Games.Application.Goals;
using Games.Domain.Goals;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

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
                goal.Id, goal.Type.Kind, goal.Type.ChallengeKind, goal.TargetValue, goal.Progress, goal.Deadline, goal.CreatedAt))
            .ToListAsync();
    }

    public Task<GoalDto?> GetByUserAsync(Guid userId, Guid id)
    {
        return _dbContext.Goals
            .Where(goal => goal.Id == id && goal.UserId == userId)
            .Select(goal => new GoalDto(
                goal.Id, goal.Type.Kind, goal.Type.ChallengeKind, goal.TargetValue, goal.Progress, goal.Deadline, goal.CreatedAt))
            .FirstOrDefaultAsync();
    }

    public async Task<PageResult<GoalHistoryItemDto>> GetHistoryAsync(Guid userId, int page, int pageSize)
    {
        var ended = _dbContext.Goals
            .Where(goal => goal.UserId == userId && goal.Status != GoalStatus.Active);

        var totalCount = await ended.CountAsync();
        var items = await ended
            .OrderByDescending(goal => goal.FulfilledAt ?? goal.Deadline)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(goal => new GoalHistoryItemDto(
                goal.Id, goal.Type.Kind, goal.Type.ChallengeKind, goal.TargetValue, goal.Deadline, goal.Status, goal.FulfilledAt))
            .ToListAsync();

        return new PageResult<GoalHistoryItemDto>(items, totalCount);
    }

    public async Task<GoalStatisticsDto> GetStatisticsAsync(Guid userId)
    {
        var ended = await _dbContext.Goals
            .Where(goal => goal.UserId == userId && goal.Status != GoalStatus.Active)
            .Select(goal => new { goal.Type.Kind, goal.Status, goal.CreatedAt, goal.FulfilledAt })
            .ToListAsync();

        var byKind = Enum.GetValues<GoalKind>()
            .Select(kind =>
            {
                var ofKind = ended.Where(goal => goal.Kind == kind).ToList();
                double? percent = ofKind.Count == 0
                    ? null
                    : 100.0 * ofKind.Count(goal => goal.Status == GoalStatus.Fulfilled) / ofKind.Count;
                return new GoalKindStatisticsDto(kind, percent);
            })
            .ToList();

        var fulfilled = ended.Where(goal => goal.Status == GoalStatus.Fulfilled).ToList();
        double? averageHours = fulfilled.Count == 0
            ? null
            : fulfilled.Average(goal => (goal.FulfilledAt!.Value - goal.CreatedAt).TotalHours);

        return new GoalStatisticsDto(byKind, averageHours);
    }
}
