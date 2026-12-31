using Exploration.Application.Postcards;
using Exploration.Domain.Postcards;

namespace Exploration.Infrastructure.Persistence.Postcards;

internal sealed class PostcardRepository : IPostcardRepository
{
    private readonly ExplorationDbContext _dbContext;

    public PostcardRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Add(Postcard postcard)
    {
        _dbContext.Postcards.Add(postcard);
    }
}
