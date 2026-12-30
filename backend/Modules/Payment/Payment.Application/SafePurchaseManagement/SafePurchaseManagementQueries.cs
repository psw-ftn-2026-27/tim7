using Exploration.Contracts;
using Payment.Application.SafePurchases;
using Payment.Domain.SafePurchases;

namespace Payment.Application.SafePurchaseManagement;

public sealed class SafePurchaseManagementQueries
{
    private readonly ISafePurchaseOptionReadRepository _optionReadRepository;
    private readonly IExplorationApi _explorationApi;

    public SafePurchaseManagementQueries(ISafePurchaseOptionReadRepository optionReadRepository, IExplorationApi explorationApi)
    {
        _optionReadRepository = optionReadRepository;
        _explorationApi = explorationApi;
    }

    // A tour without a stored option has safe purchase turned off.
    public async Task<SafePurchaseToursDto> GetMySafePurchaseToursAsync(Guid authorId)
    {
        var tours = await _explorationApi.GetToursForSaleByAuthorAsync(authorId);
        var enabledTourIds = await _optionReadRepository.GetEnabledTourIdsByAuthorAsync(authorId);

        return new SafePurchaseToursDto(
            SafePurchaseOption.MinimumPricePercentage,
            SafePurchaseOption.DeadlineInDays,
            tours
                .Select(tour => new SafePurchaseTourDto(tour.TourId, tour.Name, tour.Amount.GetValueOrDefault(), enabledTourIds.Contains(tour.TourId)))
                .ToList());
    }
}
