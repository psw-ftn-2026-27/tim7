using Payment.Domain.Discounts;

namespace Payment.Application.Discounts;

public interface IDiscountRepository
{
    Task<Discount?> GetByIdAsync(Guid id);
    Task<List<Discount>> GetByAuthorAsync(Guid authorId);
    Task<List<Discount>> GetActiveAsync(DateTime now);
    Task<Discount?> GetActiveByProductAsync(Guid entityId, DateTime now);
    void Add(Discount discount);
    void Remove(Discount discount);
}
