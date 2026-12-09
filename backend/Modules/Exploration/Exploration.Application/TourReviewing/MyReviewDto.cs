using Exploration.Domain.Reviews;

namespace Exploration.Application.TourReviewing;

// Wrapped so that "no review yet" and "all conditions met" come back as nulls in a 200 instead of a bare 204.
public sealed record MyReviewDto(ReviewDto? Review, UnmetReviewCondition? UnmetCondition);
