using Microsoft.EntityFrameworkCore;
using Payment.Application.DiscountManagement;
using Payment.Application.Discounts;
using Payment.Domain.Discounts;

namespace Payment.Infrastructure.Persistence.Discounts;

internal sealed class DiscountReadRepository : IDiscountReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public DiscountReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // The status is derived in the projection the same way as Discount.StatusAt.
    public Task<List<DiscountDto>> GetByAuthorAsync(Guid authorId, DateTime now)
    {
        return _dbContext.Discounts
            .Where(discount => discount.AuthorId == authorId)
            .OrderByDescending(discount => discount.Period.Start)
            .Select(discount => new DiscountDto(
                discount.Id,
                discount.Products.Select(product => new DiscountedProductDto(product.EntityId, product.Kind, product.Name)).ToList(),
                discount.Percentage,
                discount.Period.Start,
                discount.Period.End,
                now < discount.Period.Start
                    ? DiscountStatus.Scheduled
                    : now < discount.Period.End ? DiscountStatus.Active : DiscountStatus.Ended))
            .ToListAsync();
    }
}
