namespace Payment.Application.TopUpRequesting;

// TourId is null when the request is sent from the wallet instead of a tour offer.
public sealed record RequestTopUpDto(int Amount, Guid? TourId);
