using Exploration.Application.Reviews;
using Exploration.Application.TourReviewing;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Reviews;

internal sealed class ReviewReadRepository : IReviewReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public ReviewReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ReviewDto?> GetByTouristAndTourAsync(Guid touristId, Guid tourId)
    {
        return _dbContext.Reviews
            .Where(review => review.TouristId == touristId && review.TourId == tourId)
            .Select(review => new ReviewDto(
                review.Id,
                review.Rating.Value,
                review.Comment,
                review.Images,
                review.CreatedAt,
                review.UpdatedAt,
                review.CompletionPercentage))
            .FirstOrDefaultAsync();
    }
}
