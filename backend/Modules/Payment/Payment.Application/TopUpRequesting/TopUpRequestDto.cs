using Payment.Domain.TopUpRequests;

namespace Payment.Application.TopUpRequesting;

// TourName is null for a request sent from the wallet. RejectionReason is null unless the request was rejected,
// and IsDepositReversed is true only for an approved request whose deposit was reversed afterwards.
public sealed record TopUpRequestDto(
    Guid Id,
    int Amount,
    string? TourName,
    DateTime CreatedAt,
    TopUpRequestStatus Status,
    string? RejectionReason,
    bool IsDepositReversed);
