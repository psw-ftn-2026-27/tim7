using Payment.Domain.Carts;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class ShoppingCartSeed
{
    public static readonly ShoppingCart CartWithTourUnknownToExploration = new(DemoUsers.Explorer2);

    public static readonly ShoppingCart CartWithTourOnActiveDiscount = new(DemoUsers.Explorer3);

    static ShoppingCartSeed()
    {
        CartWithTourUnknownToExploration.AddItem(Guid.NewGuid(), "Tour unknown to Exploration", 30, null, Guid.NewGuid());

        CartWithTourOnActiveDiscount.AddItem(DiscountSeed.ExplorerActiveDiscount.Products[0].EntityId, "Petrovaradin Fortress", 50, 35, WellKnownUsers.Explorer);
    }

    public static ShoppingCart[] All => [CartWithTourUnknownToExploration, CartWithTourOnActiveDiscount];
}
