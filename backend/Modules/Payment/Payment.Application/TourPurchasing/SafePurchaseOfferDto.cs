namespace Payment.Application.TourPurchasing;

// The full price is the price of the offer; MinimumPrice is null for a tour that has no price.
// IsAvailable ignores the balance. Exists is true once the caller has a safe purchase of the tour, ongoing or concluded.
public sealed record SafePurchaseOfferDto(bool IsAvailable, bool Exists, int? MinimumPrice, int DeadlineInDays);
