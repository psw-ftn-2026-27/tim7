namespace Payment.Application.PromotionSuggesting;

public sealed record SuggestedProductDto(Guid EntityId, string Name, int OriginalPrice, int DiscountedPrice);
