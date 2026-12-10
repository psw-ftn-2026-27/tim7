using Exploration.Application.TourReviewing;

namespace Exploration.Application.Reviews;

public interface IReviewReadRepository
{
    Task<ReviewDto?> GetByTouristAndTourAsync(Guid touristId, Guid tourId);
    Task<TourReviewsDto> GetByTourAsync(Guid tourId, ReviewSortCriterion sortBy, ReviewSortDirection direction);
}
