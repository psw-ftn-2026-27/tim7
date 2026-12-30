namespace Payment.Domain.Promotions;

// HasDiscount tells whether a discount of the product overlaps the period of the proposed one.
public sealed record LeastSoldProduct(Guid EntityId, string Name, int SaleCount, bool HasDiscount);
