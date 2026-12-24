using Exploration.Contracts;
using Payment.Application.TopUpRequests;
using Payment.Domain.TopUpRequests;
using Shared.Domain.Exceptions;

namespace Payment.Application.TopUpRequesting;

public sealed class TopUpRequestingService
{
    private readonly ITopUpRequestRepository _requestRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExplorationApi _explorationApi;

    public TopUpRequestingService(ITopUpRequestRepository requestRepository, IUnitOfWork unitOfWork, IExplorationApi explorationApi)
    {
        _requestRepository = requestRepository;
        _unitOfWork = unitOfWork;
        _explorationApi = explorationApi;
    }

    public async Task<Guid> RequestTopUpAsync(Guid userId, int amount, Guid? tourId)
    {
        RequestedTour? requestedTour = null;
        if (tourId is not null)
        {
            var tour = await _explorationApi.GetTourForSaleAsync(tourId.Value);
            if (tour is null)
            {
                throw new NotFoundException("The tour does not exist.");
            }

            requestedTour = new RequestedTour(tour.TourId, tour.Name, tour.Amount);
        }

        var request = new TopUpRequest(userId, amount, requestedTour, DateTime.UtcNow);
        _requestRepository.Add(request);

        await _unitOfWork.SaveChangesAsync();
        return request.Id;
    }

    public async Task WithdrawRequestAsync(Guid userId, Guid requestId)
    {
        var request = await _requestRepository.GetByIdAsync(requestId);
        if (request is null)
        {
            throw new NotFoundException("The top-up request does not exist.");
        }

        request.Withdraw(userId);

        await _unitOfWork.SaveChangesAsync();
    }
}
