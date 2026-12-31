using Exploration.Application.Postcards;
using Exploration.Domain.Postcards;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Postcards;

internal sealed class PostcardRepository : IPostcardRepository
{
    private readonly ExplorationDbContext _dbContext;

    public PostcardRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Postcard?> GetByIdAsync(Guid id)
    {
        return _dbContext.Postcards.FirstOrDefaultAsync(postcard => postcard.Id == id);
    }

    public Task<List<Postcard>> GetByTourAsync(Guid tourId)
    {
        return _dbContext.Postcards.Where(postcard => postcard.TourId == tourId).ToListAsync();
    }

    public void Add(Postcard postcard)
    {
        _dbContext.Postcards.Add(postcard);
    }
}
