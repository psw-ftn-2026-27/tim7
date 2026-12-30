namespace Payment.Domain.Promotions;

public sealed record SuggestedProduct(Guid EntityId, string Name, int OriginalPrice, int DiscountedPrice);
