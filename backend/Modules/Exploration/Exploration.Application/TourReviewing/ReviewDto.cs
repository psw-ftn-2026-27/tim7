namespace Exploration.Application.TourReviewing;

public sealed record ReviewDto(
    Guid Id,
    int Rating,
    string Comment,
    List<string> Images,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    double CompletionPercentage);
