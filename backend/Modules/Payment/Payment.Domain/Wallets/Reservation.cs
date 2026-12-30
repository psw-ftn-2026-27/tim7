using Shared.Domain.Exceptions;

namespace Payment.Domain.Wallets;

public sealed record Reservation
{
    public Guid EntityId { get; private init; }
    public int Amount { get; private init; }

    private Reservation() { }

    // The amount is zero when the minimum price already covers the full price, as for a tour of 1 EC.
    public Reservation(Guid entityId, int amount)
    {
        if (amount < 0)
        {
            throw new DomainException("A reserved amount cannot be negative.");
        }

        EntityId = entityId;
        Amount = amount;
    }
}
