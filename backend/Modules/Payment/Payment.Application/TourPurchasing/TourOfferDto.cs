namespace Payment.Application.TourPurchasing;

// Price is null for a tour that is not for sale (free or a draft). Balance is the caller's wallet balance.
public sealed record TourOfferDto(string Name, int? Price, int Balance);
