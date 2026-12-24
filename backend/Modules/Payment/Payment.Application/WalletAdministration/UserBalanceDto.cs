namespace Payment.Application.WalletAdministration;

// Name is the first and last name, or the e-mail for an account without a profile.
public sealed record UserBalanceDto(Guid UserId, string Email, string Name, int Balance);
