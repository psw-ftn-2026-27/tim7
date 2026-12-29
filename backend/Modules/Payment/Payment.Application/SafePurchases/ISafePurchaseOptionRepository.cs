using Payment.Domain.SafePurchases;

namespace Payment.Application.SafePurchases;

public interface ISafePurchaseOptionRepository
{
    Task<SafePurchaseOption?> GetByTourIdAsync(Guid tourId);
    void Add(SafePurchaseOption option);
}
