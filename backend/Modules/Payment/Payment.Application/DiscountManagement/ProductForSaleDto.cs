using Payment.Domain.Discounts;

namespace Payment.Application.DiscountManagement;

public sealed record ProductForSaleDto(Guid EntityId, DiscountedProductKind Kind, string Name, int Price);
