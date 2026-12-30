using Payment.Application.SafePurchases;
using Payment.Application.Tokens;
using Payment.Contracts;

namespace Payment.Application;

public sealed class PaymentApi : IPaymentApi
{
    private readonly IPurchaseTokenReadRepository _tokenReadRepository;
    private readonly ISafePurchaseRepository _safePurchaseRepository;

    public PaymentApi(IPurchaseTokenReadRepository tokenReadRepository, ISafePurchaseRepository safePurchaseRepository)
    {
        _tokenReadRepository = tokenReadRepository;
        _safePurchaseRepository = safePurchaseRepository;
    }

    // A tour bought safely counts as purchased while the safe purchase gives access to it.
    public async Task<bool> HasPurchasedAsync(Guid userId, Guid entityId)
    {
        if (await _tokenReadRepository.ExistsAsync(userId, entityId))
        {
            return true;
        }

        var safePurchase = await _safePurchaseRepository.GetByBuyerAndTourAsync(userId, entityId);
        return safePurchase is not null && safePurchase.GivesAccess();
    }

    public async Task<List<Guid>> GetPurchasedEntityIdsAsync(Guid userId)
    {
        var boughtEntityIds = await _tokenReadRepository.GetEntityIdsByUserAsync(userId);
        var safePurchases = await _safePurchaseRepository.GetByBuyerIdAsync(userId);

        // A fully completed safe purchase has a token too, so its tour would otherwise appear twice.
        return boughtEntityIds
            .Union(safePurchases.Where(purchase => purchase.GivesAccess()).Select(purchase => purchase.TourId))
            .ToList();
    }
}
