using Exploration.Application.TourExecutions;
using Exploration.Domain.TourExecutions;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.TourExecutions;

internal sealed class TourExecutionRepository : ITourExecutionRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourExecutionRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Another tourist's session is not found, the same as one that does not exist.
    public Task<TourExecution?> GetByIdAndTouristAsync(Guid tourExecutionId, Guid touristId)
    {
        return _dbContext.TourExecutions.FirstOrDefaultAsync(execution =>
            execution.Id == tourExecutionId && execution.TouristId == touristId);
    }

    public Task<TourExecution?> GetActiveByTouristAsync(Guid touristId)
    {
        return _dbContext.TourExecutions.FirstOrDefaultAsync(execution =>
            execution.TouristId == touristId && execution.Status == TourExecutionStatus.Active);
    }

    // Every session of the tour, whatever its status.
    public Task<List<TourExecution>> GetByTouristAndTourAsync(Guid touristId, Guid tourId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.TourId == tourId)
            .ToListAsync();
    }

    // Completed and abandoned sessions; an active one, also when it was resumed, has not ended.
    public Task<List<TourExecution>> GetEndedByTouristAsync(Guid touristId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId
                && (execution.Status == TourExecutionStatus.Completed || execution.Status == TourExecutionStatus.Abandoned))
            .ToListAsync();
    }

    // The session started last, whatever its status; called only for a tour the tourist has a session of.
    public Task<TourExecution> GetLatestByTouristAndTourAsync(Guid touristId, Guid tourId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.TourId == tourId)
            .OrderByDescending(execution => execution.StartedAt)
            .FirstAsync();
    }

    public Task<List<TourExecution>> GetStartedFromPostcardByTourAsync(Guid tourId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TourId == tourId && execution.PostcardId != null)
            .ToListAsync();
    }

    public void Add(TourExecution tourExecution)
    {
        _dbContext.TourExecutions.Add(tourExecution);
    }
}
