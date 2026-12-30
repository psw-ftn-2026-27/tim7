namespace Payment.Application.WalletBrowsing;

// The part of a safe purchase's price that is held until the purchase is concluded.
public sealed record ReservationDto(Guid TourId, string? TourName, int Amount);
