using Exploration.Application.Postcards;
using Exploration.Application.PostcardSending;
using Exploration.Application.Tours;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Postcards;

internal sealed class PostcardReadRepository : IPostcardReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public PostcardReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PostcardDto?> GetByIdAsync(Guid id)
    {
        return _dbContext.Postcards
            .Where(postcard => postcard.Id == id)
            .Select(postcard => new PostcardDto(
                postcard.KeyPointName,
                postcard.Image,
                new LocationDto(postcard.Location.Latitude, postcard.Location.Longitude),
                postcard.Excerpt.Text,
                postcard.Message))
            .FirstOrDefaultAsync();
    }
}
