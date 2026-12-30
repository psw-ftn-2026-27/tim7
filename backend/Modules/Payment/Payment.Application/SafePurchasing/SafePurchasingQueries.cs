using Exploration.Contracts;
using Payment.Application.SafePurchases;
using Payment.Domain.SafePurchases;
using Shared.Domain.Exceptions;

namespace Payment.Application.SafePurchasing;

public sealed class SafePurchasingQueries
{
    private readonly ISafePurchaseRepository _purchaseRepository;
    private readonly IExplorationApi _explorationApi;

    public SafePurchasingQueries(ISafePurchaseRepository purchaseRepository, IExplorationApi explorationApi)
    {
        _purchaseRepository = purchaseRepository;
        _explorationApi = explorationApi;
    }

    // Never concludes the purchase, not even after its deadline; the periodic job does.
    public async Task<SafePurchaseDto> GetSafePurchaseAsync(Guid buyerId, Guid tourId)
    {
        var purchase = await _purchaseRepository.GetByBuyerAndTourAsync(buyerId, tourId);
        if (purchase is null)
        {
            throw new NotFoundException("The user has no safe purchase of the tour.");
        }

        var tours = await _explorationApi.GetToursByIdsAsync([tourId]);
        var tour = tours.FirstOrDefault();
        if (tour is null)
        {
            throw new NotFoundException("The tour does not exist.");
        }

        var outcome = ToOutcome(purchase);
        var progress = outcome is null ? ToProgress(purchase, await GetProgressAsync(purchase, DateTime.UtcNow)) : null;

        return new SafePurchaseDto(tourId, tour.Name, purchase.FullPrice, purchase.MinimumPrice, purchase.Deadline, progress, outcome);
    }

    // A purchase of a fully completed tour is left out: nothing is missing, and the periodic job is about to conclude it.
    public async Task<List<ExpiringSafePurchaseDto>> GetExpiringSafePurchasesAsync(Guid buyerId)
    {
        var now = DateTime.UtcNow;
        var purchases = await _purchaseRepository.GetByBuyerIdAsync(buyerId);
        var expiringPurchases = purchases.Where(purchase => purchase.IsExpiring(now)).OrderBy(purchase => purchase.Deadline).ToList();
        var tours = await _explorationApi.GetToursByIdsAsync(expiringPurchases.Select(purchase => purchase.TourId).ToList());

        var expiring = new List<ExpiringSafePurchaseDto>();
        foreach (var purchase in expiringPurchases)
        {
            var progress = await GetProgressAsync(purchase, now);
            var missingKeyPoints = progress.TotalKeyPoints - progress.CompletedKeyPoints;
            if (missingKeyPoints > 0)
            {
                expiring.Add(new ExpiringSafePurchaseDto(
                    purchase.TourId,
                    tours.First(tour => tour.TourId == purchase.TourId).Name,
                    purchase.Deadline,
                    missingKeyPoints,
                    purchase.PriceFor((decimal)progress.CompletedKeyPoints / progress.TotalKeyPoints)));
            }
        }

        return expiring;
    }

    private async Task<TouristProgressDto> GetProgressAsync(SafePurchase purchase, DateTime now)
    {
        var progress = await _explorationApi.GetTouristProgressAsync(purchase.BuyerId, purchase.TourId, purchase.ProgressCutoff(now));
        if (progress is null)
        {
            throw new NotFoundException("The tour does not exist.");
        }

        return progress;
    }

    private static SafePurchaseProgressDto ToProgress(SafePurchase purchase, TouristProgressDto progress)
    {
        var pricePath = new List<PricePointDto>();
        for (var completedKeyPoints = 0; completedKeyPoints <= progress.TotalKeyPoints; completedKeyPoints++)
        {
            var price = purchase.PriceFor((decimal)completedKeyPoints / progress.TotalKeyPoints);
            pricePath.Add(new PricePointDto(completedKeyPoints, price, purchase.FullPrice - price));
        }

        var current = pricePath[progress.CompletedKeyPoints];
        return new SafePurchaseProgressDto(progress.CompletedKeyPoints, current.Price, current.Refund, pricePath);
    }

    private static SafePurchaseOutcomeDto? ToOutcome(SafePurchase purchase)
    {
        if (purchase.Outcome is null)
        {
            return null;
        }

        var finalPrice = purchase.FinalPrice.GetValueOrDefault();
        return new SafePurchaseOutcomeDto(purchase.Outcome.Value, purchase.ConcludedAt.GetValueOrDefault(), finalPrice, purchase.FullPrice - finalPrice);
    }
}
