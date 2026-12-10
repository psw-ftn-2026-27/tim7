using Payment.Application.DiscountManagement;

namespace Payment.Application.Discounts;

public interface IDiscountReadRepository
{
    Task<List<DiscountDto>> GetByAuthorAsync(Guid authorId, DateTime now);
}
