namespace Payment.Application.SafePurchases;

public interface ISafePurchaseOptionReadRepository
{
    Task<List<Guid>> GetEnabledTourIdsByAuthorAsync(Guid authorId);
}
