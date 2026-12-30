using Payment.Domain.SafePurchases;

namespace Payment.Application.SafePurchasing;

public sealed record SafePurchaseOutcomeDto(SafePurchaseOutcome Kind, DateTime ConcludedAt, int FinalPrice, int Refund);
