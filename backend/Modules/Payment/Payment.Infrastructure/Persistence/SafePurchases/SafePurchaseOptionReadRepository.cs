using Microsoft.EntityFrameworkCore;
using Payment.Application.SafePurchases;

namespace Payment.Infrastructure.Persistence.SafePurchases;

internal sealed class SafePurchaseOptionReadRepository : ISafePurchaseOptionReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public SafePurchaseOptionReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Guid>> GetEnabledTourIdsByAuthorAsync(Guid authorId)
    {
        return _dbContext.SafePurchaseOptions
            .Where(option => option.AuthorId == authorId && option.IsEnabled)
            .Select(option => option.TourId)
            .ToListAsync();
    }
}
