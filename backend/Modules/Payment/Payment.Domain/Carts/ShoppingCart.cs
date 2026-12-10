using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Carts;

public sealed class ShoppingCart : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    public Guid UserId { get; private set; }
    public IReadOnlyList<OrderItem> Items => _items;

    private ShoppingCart() { }

    public ShoppingCart(Guid userId) : base(Guid.NewGuid())
    {
        UserId = userId;
    }

    // The discounted price is empty unless the item is added while its discount is active.
    public void AddItem(Guid entityId, string name, int originalPrice, int? discountedPrice, Guid ownerId)
    {
        if (_items.Any(item => item.EntityId == entityId))
        {
            throw new DomainException("The item is already in the cart.");
        }
        if (ownerId == UserId)
        {
            throw new DomainException("You cannot buy your own item.");
        }

        _items.Add(new OrderItem(entityId, name, originalPrice, discountedPrice, ownerId));
    }

    public void RemoveItem(Guid entityId)
    {
        _items.Remove(GetItem(entityId));
    }

    // Safe to repeat: applying the same discounted price again leaves the item as it was.
    public void ApplyDiscount(Guid entityId, int discountedPrice)
    {
        ReplacePrice(GetItem(entityId), discountedPrice);
    }

    // Safe to repeat: an item without a discounted price keeps its original price.
    public void RemoveDiscount(Guid entityId)
    {
        ReplacePrice(GetItem(entityId), null);
    }

    public int TotalPrice()
    {
        return _items.Sum(item => item.Price());
    }

    public void Clear()
    {
        _items.Clear();
    }

    private OrderItem GetItem(Guid entityId)
    {
        var item = _items.FirstOrDefault(item => item.EntityId == entityId);
        if (item is null)
        {
            throw new DomainException("The item is not in the cart.");
        }

        return item;
    }

    // An order item is a value object, so a new price replaces the item instead of changing it.
    private void ReplacePrice(OrderItem item, int? discountedPrice)
    {
        var index = _items.IndexOf(item);
        _items[index] = new OrderItem(item.EntityId, item.Name, item.OriginalPrice, discountedPrice, item.OwnerId);
    }
}
