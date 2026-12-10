using Payment.Domain.Carts;

namespace Payment.Application.Carts;

public interface IShoppingCartRepository
{
    Task<ShoppingCart?> GetByUserIdAsync(Guid userId);
    Task<List<ShoppingCart>> GetContainingAnyAsync(IReadOnlyCollection<Guid> entityIds);
    void Add(ShoppingCart cart);
}
