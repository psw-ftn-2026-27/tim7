namespace Payment.Application.TourPurchasing;

// DiscountedPrice is null when the item is not on a discount; the buyer then pays OriginalPrice.
public sealed record CartItemDto(Guid EntityId, string Name, int OriginalPrice, int? DiscountedPrice);
