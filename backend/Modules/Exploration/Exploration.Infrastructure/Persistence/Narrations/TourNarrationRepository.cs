using Exploration.Application.Narrations;
using Exploration.Domain.Narrations;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Narrations;

internal sealed class TourNarrationRepository : ITourNarrationRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourNarrationRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TourNarration?> GetByTourAsync(Guid tourId)
    {
        return _dbContext.TourNarrations.FirstOrDefaultAsync(narration => narration.TourId == tourId);
    }

    public void Add(TourNarration narration)
    {
        _dbContext.TourNarrations.Add(narration);
    }

    public void Remove(TourNarration narration)
    {
        _dbContext.TourNarrations.Remove(narration);
    }
}
