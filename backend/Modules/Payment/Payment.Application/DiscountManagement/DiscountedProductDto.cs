using Payment.Domain.Discounts;

namespace Payment.Application.DiscountManagement;

public sealed record DiscountedProductDto(Guid EntityId, DiscountedProductKind Kind, string Name);
