namespace Payment.Application.PromotionSuggesting;

// HasDiscount tells whether a discount of the product overlaps the period of the proposed one.
public sealed record LeastSoldProductDto(Guid EntityId, string Name, int SaleCount, bool HasDiscount);
