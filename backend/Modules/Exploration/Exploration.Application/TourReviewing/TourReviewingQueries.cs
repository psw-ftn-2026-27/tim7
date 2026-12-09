using Exploration.Application.Reviews;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.Reviews;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourReviewing;

public sealed class TourReviewingQueries
{
    private readonly IReviewReadRepository _reviewReadRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly IPaymentApi _paymentApi;
    private readonly TourReviewer _tourReviewer;

    public TourReviewingQueries(
        IReviewReadRepository reviewReadRepository,
        ITourRepository tourRepository,
        ITourExecutionRepository tourExecutionRepository,
        IPaymentApi paymentApi,
        TourReviewer tourReviewer)
    {
        _reviewReadRepository = reviewReadRepository;
        _tourRepository = tourRepository;
        _tourExecutionRepository = tourExecutionRepository;
        _paymentApi = paymentApi;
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
}
