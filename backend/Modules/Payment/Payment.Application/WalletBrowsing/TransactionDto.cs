using Payment.Domain.Wallets;

namespace Payment.Application.WalletBrowsing;

// AdministratorId and AdministratorName are set for a deposit, EntityId for a purchase and an earning.
// AdministratorName is the administrator's first and last name, or the e-mail for an account without a profile.
public sealed record TransactionDto(int Amount, DateTime CreatedAt, Guid? AdministratorId, string? AdministratorName, bool IsReversed, TransactionKind Kind, Guid? EntityId);
