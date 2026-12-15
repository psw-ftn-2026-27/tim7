using Payment.Domain.Carts;

namespace Payment.Domain.Discounts;

// The scheduled jobs may run late or more than once, so each method checks the discount's status at the moment it runs.
public sealed class DiscountPricing
{
    public void Start(Discount discount, IReadOnlyCollection<ShoppingCart> carts, DateTime now)
    {
        if (discount.StatusAt(now) != DiscountStatus.Active)
        {
            return;
        }

        foreach (var cart in carts)
        {
            foreach (var item in DiscountedItems(discount, cart))
            {
                cart.ApplyDiscount(item.EntityId, discount.DiscountedPrice(item.OriginalPrice));
            }
        }
    }

    public void End(Discount discount, IReadOnlyCollection<ShoppingCart> carts, DateTime now)
    {
        if (discount.StatusAt(now) == DiscountStatus.Active)
        {
            return;
        }

        foreach (var cart in carts)
        {
            foreach (var item in DiscountedItems(discount, cart))
            {
                cart.RemoveDiscount(item.EntityId);
            }
        }
    }

    // A copy of the matching items, because changing a price replaces the item in the cart.
    private static List<OrderItem> DiscountedItems(Discount discount, ShoppingCart cart)
    {
        return cart.Items
            .Where(item => discount.Products.Any(product => product.EntityId == item.EntityId))
            .ToList();
    }
}
