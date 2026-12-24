namespace Exploration.Application.TourReviewing;

// AuthorName is filled by the queries class from Identity; the read repository leaves it null.
public sealed record TourReviewDto(
    Guid Id,
    Guid TouristId,
    string? AuthorName,
    int Rating,
    string Comment,
    List<string> Images,
    DateTime CreatedAt);
