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

    public void Add(TourExecution tourExecution)
    {
        _dbContext.TourExecutions.Add(tourExecution);
    }
}
