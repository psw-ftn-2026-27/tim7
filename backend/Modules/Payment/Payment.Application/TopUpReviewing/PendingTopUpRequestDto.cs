namespace Payment.Application.TopUpReviewing;

// UserName is the first and last name, or the e-mail for an account without a profile. TourName is null for a request sent from the wallet.
public sealed record PendingTopUpRequestDto(Guid Id, Guid UserId, string? UserName, int Amount, string? TourName, DateTime CreatedAt);
