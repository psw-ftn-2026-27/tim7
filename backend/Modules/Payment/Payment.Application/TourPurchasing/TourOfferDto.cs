namespace Payment.Application.TourPurchasing;

// Price is null for a tour that is not for sale (free or a draft). AvailableBalance is what the caller can spend.
// DiscountedPrice and DiscountEnd are null unless the tour is on an active discount.
public sealed record TourOfferDto(string Name, int? Price, int AvailableBalance, int? DiscountedPrice, DateTime? DiscountEnd, SafePurchaseOfferDto SafePurchase);
