namespace Exploration.Application.TourReviewing;

// AverageRating is null for a tour without reviews; RatingCounts always holds the ratings 1 to 5, zeros included.
public sealed record TourReviewsDto(
    double? AverageRating,
    int TotalCount,
    List<RatingCountDto> RatingCounts,
    List<TourReviewDto> Reviews);
