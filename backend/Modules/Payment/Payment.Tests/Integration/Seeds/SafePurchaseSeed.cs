using Payment.Domain.SafePurchases;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class SafePurchaseSeed
{
    public static readonly SafePurchase ExplorerOngoingPurchase = new(WellKnownUsers.Explorer, Guid.NewGuid(), WellKnownUsers.SecondExplorer, 100, DateTime.UtcNow.AddDays(-2));

    public static readonly SafePurchase ExplorerAbandonedPurchase = new(WellKnownUsers.Explorer, Guid.NewGuid(), WellKnownUsers.SecondExplorer, 100, DateTime.UtcNow.AddDays(-2));

    static SafePurchaseSeed()
    {
        ExplorerAbandonedPurchase.Abandon(0.5m, DateTime.UtcNow.AddDays(-1));
    }

    public static SafePurchase[] All => [ExplorerOngoingPurchase, ExplorerAbandonedPurchase];
}
