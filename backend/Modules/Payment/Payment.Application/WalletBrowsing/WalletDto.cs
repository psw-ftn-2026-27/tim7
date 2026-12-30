namespace Payment.Application.WalletBrowsing;

// AvailableBalance is the balance without the reservations; only it can be spent.
public sealed record WalletDto(int Balance, int AvailableBalance, List<ReservationDto> Reservations, List<TransactionDto> Transactions);
