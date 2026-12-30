using Payment.Domain.SafePurchases;

namespace Payment.Application.SafePurchases;

public interface ISafePurchaseRepository
{
    Task<SafePurchase?> GetByBuyerAndTourAsync(Guid buyerId, Guid tourId);
    Task<List<SafePurchase>> GetByBuyerIdAsync(Guid buyerId);
    Task<List<SafePurchase>> GetOngoingAsync();
    void Add(SafePurchase purchase);
}
