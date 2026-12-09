using Payment.Domain.TopUpRequests;

namespace Payment.Application.TopUpRequesting;

// TourName is null for a request sent from the wallet.
public sealed record TopUpRequestDto(Guid Id, int Amount, string? TourName, DateTime CreatedAt, TopUpRequestStatus Status);
