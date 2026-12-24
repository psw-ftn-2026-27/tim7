namespace Payment.Application.Tokens;

public interface IPurchaseTokenReadRepository
{
    Task<bool> ExistsAsync(Guid userId, Guid entityId);
    Task<List<Guid>> GetEntityIdsByUserAsync(Guid userId);

    // The start is inclusive and the end exclusive.
    Task<int> CountPurchasesAsync(List<Guid> entityIds, DateTime start, DateTime end);
}
