using Exploration.Application.Reviews;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.Reviews;
using Identity.Contracts;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourReviewing;

public sealed class TourReviewingQueries
{
    private readonly IReviewReadRepository _reviewReadRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourReadRepository _tourReadRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly IPaymentApi _paymentApi;
    private readonly IIdentityApi _identityApi;
    private readonly TourReviewer _tourReviewer;

    public TourReviewingQueries(
        IReviewReadRepository reviewReadRepository,
        ITourRepository tourRepository,
        ITourReadRepository tourReadRepository,
        ITourExecutionRepository tourExecutionRepository,
        IPaymentApi paymentApi,
        IIdentityApi identityApi,
        TourReviewer tourReviewer)
    {
        _reviewReadRepository = reviewReadRepository;
        _tourRepository = tourRepository;
        _tourReadRepository = tourReadRepository;
        _tourExecutionRepository = tourExecutionRepository;
        _paymentApi = paymentApi;
        _identityApi = identityApi;
        _tourReviewer = tourReviewer;
    }

    // The unmet condition comes from TourReviewer, the same place that rejects writing and editing, so the rules live once.
    public async Task<MyReviewDto> GetMyReviewAsync(Guid tourId, Guid touristId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
        var hasPurchased = await _paymentApi.HasPurchasedAsync(touristId, tour.Id);
        var executions = await _tourExecutionRepository.GetByTouristAndTourAsync(touristId, tour.Id);
        var review = await _reviewReadRepository.GetByTouristAndTourAsync(touristId, tour.Id);

        var unmetCondition = _tourReviewer.FindUnmetCondition(tour, hasPurchased, executions, DateTime.UtcNow);

        return new MyReviewDto(review, unmetCondition);
    }

    // The tour is checked the same way as on its detail page, so a missing and an unpublished tour both give 404.
    public async Task<TourReviewsDto> GetTourReviewsAsync(Guid tourId, ReviewSortCriterion sortBy, ReviewSortDirection direction)
    {
        _ = await _tourReadRepository.GetPublishedTourAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
        var tourReviews = await _reviewReadRepository.GetByTourAsync(tourId, sortBy, direction);
        var authors = await _identityApi.GetUsersByIdsAsync(
            tourReviews.Reviews.Select(review => review.TouristId).Distinct().ToList());

        var reviews = tourReviews.Reviews
            .Select(review => review with
            {
                AuthorName = ToDisplayName(authors.FirstOrDefault(user => user.Id == review.TouristId))
            })
            .ToList();

        return tourReviews with { Reviews = reviews };
    }

    // An account made before users had a profile shows its e-mail instead of a name.
    private static string? ToDisplayName(UserSummary? user)
    {
        if (user is null)
        {
            return null;
        }

        return user.FirstName is null || user.LastName is null ? user.Email : $"{user.FirstName} {user.LastName}";
    }
}
