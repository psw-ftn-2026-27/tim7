using Exploration.Application.Reviews;
using Exploration.Application.TourReviewing;
using Exploration.Domain.Reviews;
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

    // All reviews of the tour are read at once, so the summary is computed from the same list that is returned.
    public async Task<TourReviewsDto> GetByTourAsync(Guid tourId, ReviewSortCriterion sortBy, ReviewSortDirection direction)
    {
        var reviews = await Order(_dbContext.Reviews.Where(review => review.TourId == tourId), sortBy, direction)
            .Select(review => new TourReviewDto(
                review.Id,
                review.TouristId,
                null,
                review.Rating.Value,
                review.Comment,
                review.Images,
                review.CreatedAt))
            .ToListAsync();

        double? averageRating = reviews.Count == 0
            ? null
            : Math.Round(reviews.Average(review => review.Rating), 1, MidpointRounding.AwayFromZero);
        var ratingCounts = Enumerable.Range(1, 5)
            .Select(rating => new RatingCountDto(rating, reviews.Count(review => review.Rating == rating)))
            .ToList();

        return new TourReviewsDto(averageRating, reviews.Count, ratingCounts, reviews);
    }

    // Reviews with the same rating are shown from the newest.
    private static IQueryable<Review> Order(IQueryable<Review> reviews, ReviewSortCriterion sortBy, ReviewSortDirection direction)
    {
        if (sortBy == ReviewSortCriterion.Rating && direction == ReviewSortDirection.Ascending)
        {
            return reviews.OrderBy(review => review.Rating.Value).ThenByDescending(review => review.CreatedAt);
        }
        if (sortBy == ReviewSortCriterion.Rating)
        {
            return reviews.OrderByDescending(review => review.Rating.Value).ThenByDescending(review => review.CreatedAt);
        }
        if (direction == ReviewSortDirection.Ascending)
        {
            return reviews.OrderBy(review => review.CreatedAt);
        }
        return reviews.OrderByDescending(review => review.CreatedAt);
    }
}
