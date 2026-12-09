using Exploration.Application.Reviews;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.Reviews;
using Payment.Contracts;
using Shared.Domain.Exceptions;
using Shared.Domain.Images;

namespace Exploration.Application.TourReviewing;

public sealed class TourReviewingService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageStore _imageStore;
    private readonly IPaymentApi _paymentApi;
    private readonly TourReviewer _tourReviewer;

    public TourReviewingService(
        IReviewRepository reviewRepository,
        ITourRepository tourRepository,
        ITourExecutionRepository tourExecutionRepository,
        IUnitOfWork unitOfWork,
        IImageStore imageStore,
        IPaymentApi paymentApi,
        TourReviewer tourReviewer)
    {
        _reviewRepository = reviewRepository;
        _tourRepository = tourRepository;
        _tourExecutionRepository = tourExecutionRepository;
        _unitOfWork = unitOfWork;
        _imageStore = imageStore;
        _paymentApi = paymentApi;
        _tourReviewer = tourReviewer;
    }

    public async Task<Guid> WriteReviewAsync(Guid tourId, Guid touristId, SaveReviewDto dto, List<ImageUploadDto> images)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
        var hasPurchased = await _paymentApi.HasPurchasedAsync(touristId, tour.Id);
        var executions = await _tourExecutionRepository.GetByTouristAndTourAsync(touristId, tour.Id);
        var existingReview = await _reviewRepository.GetByTouristAndTourAsync(touristId, tour.Id);
        var rating = new Rating(dto.Rating);
        var addresses = await SaveImagesAsync(images);

        var review = _tourReviewer.Write(touristId, tour, hasPurchased, executions, existingReview, rating, dto.Comment, addresses, DateTime.UtcNow);

        _reviewRepository.Add(review);
        await _unitOfWork.SaveChangesAsync();
        return review.Id;
    }

    // Without new images the review keeps its current ones; new images replace all of them.
    public async Task EditReviewAsync(Guid tourId, Guid touristId, SaveReviewDto dto, List<ImageUploadDto> images)
    {
        var review = await _reviewRepository.GetByTouristAndTourAsync(touristId, tourId)
            ?? throw new NotFoundException($"Tourist {touristId} has no review of tour {tourId}.");
        var tour = await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
        var hasPurchased = await _paymentApi.HasPurchasedAsync(touristId, tour.Id);
        var executions = await _tourExecutionRepository.GetByTouristAndTourAsync(touristId, tour.Id);
        var rating = new Rating(dto.Rating);
        var addresses = images.Count == 0 ? null : await SaveImagesAsync(images);

        _tourReviewer.Edit(review, tour, hasPurchased, executions, rating, dto.Comment, addresses, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    // ImageFile and ImageSelection check every image before anything is written to disk.
    // A file saved for a review that the domain then rejects is removed later by the platform's image cleanup job.
    private async Task<List<string>> SaveImagesAsync(List<ImageUploadDto> uploads)
    {
        var files = uploads
            .Select(upload => new ImageFile(upload.FileName, upload.Content, upload.Width, upload.Height))
            .ToList();

        return await _imageStore.SaveAsync(new ImageSelection(files));
    }
}
