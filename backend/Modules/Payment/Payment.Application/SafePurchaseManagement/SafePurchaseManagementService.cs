using Exploration.Contracts;
using Payment.Application.SafePurchases;
using Payment.Domain.SafePurchases;
using Shared.Domain.Exceptions;

namespace Payment.Application.SafePurchaseManagement;

public sealed class SafePurchaseManagementService
{
    private readonly ISafePurchaseOptionRepository _optionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExplorationApi _explorationApi;

    public SafePurchaseManagementService(ISafePurchaseOptionRepository optionRepository, IUnitOfWork unitOfWork, IExplorationApi explorationApi)
    {
        _optionRepository = optionRepository;
        _unitOfWork = unitOfWork;
        _explorationApi = explorationApi;
    }

    public async Task TurnOnSafePurchaseAsync(Guid authorId, Guid tourId)
    {
        var tour = await GetTourAsync(tourId);

        var option = await _optionRepository.GetByTourIdAsync(tourId);
        if (option is null)
        {
            option = new SafePurchaseOption(tour.TourId, tour.AuthorId);
            _optionRepository.Add(option);
        }

        option.TurnOn(authorId, IsForSale(tour));

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task TurnOffSafePurchaseAsync(Guid authorId, Guid tourId)
    {
        var tour = await GetTourAsync(tourId);

        var option = await _optionRepository.GetByTourIdAsync(tourId);
        if (option is null)
        {
            throw new NotFoundException("Safe purchase was never turned on for the tour.");
        }

        option.TurnOff(authorId, IsForSale(tour));

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<TourForSaleDto> GetTourAsync(Guid tourId)
    {
        var tour = await _explorationApi.GetTourForSaleAsync(tourId);
        if (tour is null)
        {
            throw new NotFoundException("The tour does not exist.");
        }

        return tour;
    }

    // Published and decided to be paid, as in TourPurchasingService; IsFree is null while the tour is a draft.
    private static bool IsForSale(TourForSaleDto tour)
    {
        return tour.IsPublished && tour.IsFree == false;
    }
}
