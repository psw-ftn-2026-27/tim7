using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Wallets;

public sealed class Wallet : AggregateRoot
{
    private readonly List<Transaction> _transactions = [];
    private readonly List<Reservation> _reservations = [];

    public Guid UserId { get; private set; }
    public IReadOnlyList<Transaction> Transactions => _transactions;
    public IReadOnlyList<Reservation> Reservations => _reservations;

    private Wallet() { }

    public Wallet(Guid userId) : base(Guid.NewGuid())
    {
        UserId = userId;
    }

    // Returns the ID of the new deposit, so an approved top-up request can keep it.
    public Guid Deposit(Guid administratorId, int amount)
    {
        if (administratorId == UserId)
        {
            throw new DomainException("An administrator cannot deposit to his own wallet.");
        }

        var deposit = new Transaction(amount, administratorId);
        _transactions.Add(deposit);
        return deposit.Id;
    }

    public void ReverseDeposit(Guid transactionId, DateTime now)
    {
        var transaction = _transactions.FirstOrDefault(transaction => transaction.Id == transactionId);
        if (transaction is null)
        {
            throw new DomainException("The deposit does not belong to this wallet.");
        }

        if (!transaction.IsReversed && AvailableBalance() - transaction.Amount < 0)
        {
            throw new DomainException("The deposit cannot be reversed because the available balance would become negative.");
        }

        transaction.Reverse(now);
    }

    public void Spend(Guid entityId, int amount, DateTime now)
    {
        if (amount > AvailableBalance())
        {
            throw new DomainException("There is not enough available EC in the wallet.");
        }

        _transactions.Add(new Transaction(TransactionKind.Purchase, entityId, amount, now));
    }

    public void Earn(Guid entityId, int amount, DateTime now)
    {
        _transactions.Add(new Transaction(TransactionKind.Earning, entityId, amount, now));
    }

    // Reserved EC stays in the balance but cannot be spent until the reservation is released.
    public void Reserve(Guid entityId, int amount)
    {
        if (amount > AvailableBalance())
        {
            throw new DomainException("There is not enough available EC in the wallet.");
        }

        _reservations.Add(new Reservation(entityId, amount));
    }

    public void ReleaseReservation(Guid entityId)
    {
        var reservation = _reservations.FirstOrDefault(reservation => reservation.EntityId == entityId);
        if (reservation is null)
        {
            throw new DomainException("The wallet has no reservation for this item.");
        }

        _reservations.Remove(reservation);
    }

    public int Balance()
    {
        return _transactions.Where(transaction => !transaction.IsReversed).Sum(transaction => transaction.Amount);
    }

    public int AvailableBalance()
    {
        return Balance() - _reservations.Sum(reservation => reservation.Amount);
    }
}
