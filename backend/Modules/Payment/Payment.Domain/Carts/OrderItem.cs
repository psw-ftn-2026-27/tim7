using Shared.Domain.Exceptions;

namespace Payment.Domain.Carts;

public sealed record OrderItem
{
    public Guid EntityId { get; private init; }
    public string Name { get; private init; } = "";
    public int OriginalPrice { get; private init; }
    // Empty when the item is not on a discount.
    public int? DiscountedPrice { get; private init; }
    public Guid OwnerId { get; private init; }

    private OrderItem() { }

    public OrderItem(Guid entityId, string name, int originalPrice, int? discountedPrice, Guid ownerId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("An order item requires a name.");
        }
        if (originalPrice <= 0)
        {
            throw new DomainException("An order item requires a price in whole EC greater than zero.");
        }
        if (discountedPrice <= 0)
        {
            throw new DomainException("A discounted price must be in whole EC greater than zero.");
        }

        EntityId = entityId;
        Name = name;
        OriginalPrice = originalPrice;
        DiscountedPrice = discountedPrice;
        OwnerId = ownerId;
    }

    // The price the buyer pays: the discounted price while the item has one, otherwise the original price.
    public int Price()
    {
        return DiscountedPrice ?? OriginalPrice;
    }
}
