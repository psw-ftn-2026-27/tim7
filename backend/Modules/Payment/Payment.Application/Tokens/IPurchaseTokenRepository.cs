using Payment.Domain.Tokens;

namespace Payment.Application.Tokens;

public interface IPurchaseTokenRepository
{
    Task<List<PurchaseToken>> GetByUserIdAsync(Guid userId);
    Task<List<PurchaseToken>> GetByEntityIdsAsync(IReadOnlyCollection<Guid> entityIds);
    void AddRange(IEnumerable<PurchaseToken> tokens);
}
