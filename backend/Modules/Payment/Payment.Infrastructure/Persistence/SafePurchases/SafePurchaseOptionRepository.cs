using Microsoft.EntityFrameworkCore;
using Payment.Application.SafePurchases;
using Payment.Domain.SafePurchases;

namespace Payment.Infrastructure.Persistence.SafePurchases;

internal sealed class SafePurchaseOptionRepository : ISafePurchaseOptionRepository
{
    private readonly PaymentDbContext _dbContext;

    public SafePurchaseOptionRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<SafePurchaseOption?> GetByTourIdAsync(Guid tourId)
    {
        return _dbContext.SafePurchaseOptions.FirstOrDefaultAsync(option => option.TourId == tourId);
    }

    public void Add(SafePurchaseOption option)
    {
        _dbContext.SafePurchaseOptions.Add(option);
    }
}
