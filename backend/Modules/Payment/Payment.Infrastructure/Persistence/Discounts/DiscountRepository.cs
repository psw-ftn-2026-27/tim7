using Microsoft.EntityFrameworkCore;
using Payment.Application.Discounts;
using Payment.Domain.Discounts;

namespace Payment.Infrastructure.Persistence.Discounts;

internal sealed class DiscountRepository : IDiscountRepository
{
    private readonly PaymentDbContext _dbContext;

    public DiscountRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Discount?> GetByIdAsync(Guid id)
    {
        return _dbContext.Discounts.FirstOrDefaultAsync(discount => discount.Id == id);
    }

    public Task<List<Discount>> GetByAuthorAsync(Guid authorId)
    {
        return _dbContext.Discounts.Where(discount => discount.AuthorId == authorId).ToListAsync();
    }

    // Active is decided the same way as Discount.StatusAt: started, and not yet at its (actual) end.
    public Task<List<Discount>> GetActiveAsync(DateTime now)
    {
        return _dbContext.Discounts
            .Where(discount => discount.Period.Start <= now && now < discount.Period.End)
            .ToListAsync();
    }

    // Products of discounts whose periods overlap are rejected when planning, so at most one active discount holds the product.
    public Task<Discount?> GetActiveByProductAsync(Guid entityId, DateTime now)
    {
        return _dbContext.Discounts
            .Where(discount => discount.Period.Start <= now && now < discount.Period.End)
            .FirstOrDefaultAsync(discount => discount.Products.Any(product => product.EntityId == entityId));
    }

    public void Add(Discount discount)
    {
        _dbContext.Discounts.Add(discount);
    }

    public void Remove(Discount discount)
    {
        _dbContext.Discounts.Remove(discount);
    }
}
