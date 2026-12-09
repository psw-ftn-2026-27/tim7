namespace Payment.Application.WalletAdministration;

// AdministratorName is the administrator's first and last name, or the e-mail for an account without a profile.
public sealed record UserDepositDto(Guid Id, int Amount, DateTime CreatedAt, Guid AdministratorId, string? AdministratorName, bool IsReversed);
