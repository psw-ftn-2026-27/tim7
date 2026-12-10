using Shared.Domain;

namespace Payment.Domain.Tokens;

public sealed class PurchaseToken : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid EntityId { get; private set; }
    // The price actually paid, which is the discounted price when the item was bought on a discount.
    public int PaidPrice { get; private set; }
    public DateTime PurchasedAt { get; private set; }

    private PurchaseToken() { }

    public PurchaseToken(Guid userId, Guid entityId, int paidPrice, DateTime purchasedAt) : base(Guid.NewGuid())
    {
        UserId = userId;
        EntityId = entityId;
        PaidPrice = paidPrice;
        PurchasedAt = purchasedAt;
    }
}
