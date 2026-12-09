namespace Exploration.Application.TourReviewing;

// Bound from the form fields of a multipart request; the images travel beside it as files.
public sealed record SaveReviewDto(int Rating, string Comment);
