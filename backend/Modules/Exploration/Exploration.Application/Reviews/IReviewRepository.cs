using Exploration.Domain.Reviews;

namespace Exploration.Application.Reviews;

public interface IReviewRepository
{
    Task<Review?> GetByTouristAndTourAsync(Guid touristId, Guid tourId);
    void Add(Review review);
}
