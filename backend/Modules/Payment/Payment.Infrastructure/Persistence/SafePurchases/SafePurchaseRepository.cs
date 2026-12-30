using Microsoft.EntityFrameworkCore;
using Payment.Application.SafePurchases;
using Payment.Domain.SafePurchases;

namespace Payment.Infrastructure.Persistence.SafePurchases;

internal sealed class SafePurchaseRepository : ISafePurchaseRepository
{
    private readonly PaymentDbContext _dbContext;

    public SafePurchaseRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<SafePurchase?> GetByBuyerAndTourAsync(Guid buyerId, Guid tourId)
    {
        return _dbContext.SafePurchases.FirstOrDefaultAsync(purchase => purchase.BuyerId == buyerId && purchase.TourId == tourId);
    }

    public Task<List<SafePurchase>> GetByBuyerIdAsync(Guid buyerId)
    {
        return _dbContext.SafePurchases.Where(purchase => purchase.BuyerId == buyerId).ToListAsync();
    }

    public Task<List<SafePurchase>> GetOngoingAsync()
    {
        return _dbContext.SafePurchases.Where(purchase => purchase.Outcome == null).ToListAsync();
    }

    public void Add(SafePurchase purchase)
    {
        _dbContext.SafePurchases.Add(purchase);
    }
}
