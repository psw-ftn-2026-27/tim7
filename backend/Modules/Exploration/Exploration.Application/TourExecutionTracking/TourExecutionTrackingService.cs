using Exploration.Application.Postcards;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Payment.Contracts;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourExecutionTracking;

public sealed class TourExecutionTrackingService
{
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IPostcardRepository _postcardRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentApi _paymentApi;
    private readonly TourExecutionStarter _tourExecutionStarter;
    private readonly TourProgress _tourProgress;

    public TourExecutionTrackingService(
        ITourExecutionRepository tourExecutionRepository,
        ITourRepository tourRepository,
        IPostcardRepository postcardRepository,
        IUnitOfWork unitOfWork,
        IPaymentApi paymentApi,
        TourExecutionStarter tourExecutionStarter,
        TourProgress tourProgress)
    {
        _tourExecutionRepository = tourExecutionRepository;
        _tourRepository = tourRepository;
        _postcardRepository = postcardRepository;
        _unitOfWork = unitOfWork;
        _paymentApi = paymentApi;
        _tourExecutionStarter = tourExecutionStarter;
        _tourProgress = tourProgress;
    }

    public async Task<Guid> StartTourAsync(Guid touristId, StartTourDto dto)
    {
        var tour = await _tourRepository.GetByIdAsync(dto.TourId)
            ?? throw new NotFoundException($"Tour {dto.TourId} does not exist.");
        var startLocation = new Location(dto.StartLocation.Latitude, dto.StartLocation.Longitude);
        var hasPurchased = await _paymentApi.HasPurchasedAsync(touristId, tour.Id);
        var activeExecution = await _tourExecutionRepository.GetActiveByTouristAsync(touristId);
        // A postcard that does not exist is ignored, the same as one of another tour.
        var postcard = dto.PostcardId is null ? null : await _postcardRepository.GetByIdAsync(dto.PostcardId.Value);

        var execution = _tourExecutionStarter.Start(touristId, tour, startLocation, hasPurchased, activeExecution, postcard);

        // The starter hands back the loaded active session when this tour is already active; only a new session is saved.
        if (execution != activeExecution)
        {
            _tourExecutionRepository.Add(execution);
            await _unitOfWork.SaveChangesAsync();
        }

        return execution.Id;
    }

    public async Task AbandonAsync(Guid touristId)
    {
        var execution = await _tourExecutionRepository.GetActiveByTouristAsync(touristId)
            ?? throw new NotFoundException($"Tourist {touristId} has no active tour.");

        execution.Abandon();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ResumeAsync(Guid tourExecutionId, Guid touristId)
    {
        var execution = await _tourExecutionRepository.GetByIdAndTouristAsync(tourExecutionId, touristId)
            ?? throw new NotFoundException($"Tour execution {tourExecutionId} does not exist.");
        var tour = await _tourRepository.GetByIdAsync(execution.TourId)
            ?? throw new NotFoundException($"Tour {execution.TourId} does not exist.");
        var latestExecution = await _tourExecutionRepository.GetLatestByTouristAndTourAsync(touristId, tour.Id);
        var activeExecution = await _tourExecutionRepository.GetActiveByTouristAsync(touristId);
        var hasPurchased = await _paymentApi.HasPurchasedAsync(touristId, tour.Id);

        _tourExecutionStarter.Resume(execution, tour, hasPurchased, latestExecution, activeExecution, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CheckPositionAsync(Guid touristId, LocationDto position)
    {
        var execution = await _tourExecutionRepository.GetActiveByTouristAsync(touristId)
            ?? throw new NotFoundException($"Tourist {touristId} has no active tour.");
        var tour = await _tourRepository.GetByIdAsync(execution.TourId)
            ?? throw new NotFoundException($"Tour {execution.TourId} does not exist.");
        var hasPurchased = await _paymentApi.HasPurchasedAsync(touristId, tour.Id);

        _tourProgress.CheckPosition(execution, tour, hasPurchased, new Location(position.Latitude, position.Longitude));
        await _unitOfWork.SaveChangesAsync();
    }
}
