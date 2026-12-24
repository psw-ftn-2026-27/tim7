namespace Payment.Application.TourPurchasing;

// Price is null for a tour that is not for sale (free or a draft). Balance is the caller's wallet balance.
// DiscountedPrice and DiscountEnd are null unless the tour is on an active discount.
public sealed record TourOfferDto(string Name, int? Price, int Balance, int? DiscountedPrice, DateTime? DiscountEnd);
