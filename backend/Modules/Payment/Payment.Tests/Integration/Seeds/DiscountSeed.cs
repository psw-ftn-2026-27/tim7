using Payment.Domain.Discounts;
using Payment.Domain.Wallets;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class DiscountSeed
{
    private static readonly Guid ExplorerTourId = Guid.NewGuid();
    private static readonly Guid SecondExplorerTourId = Guid.NewGuid();

    public static readonly Discount ExplorerScheduledDiscount = new(
        WellKnownUsers.Explorer,
        [ExplorerTourId],
        [new DiscountedProduct(ExplorerTourId, DiscountedProductKind.Tour, "Petrovaradin Fortress")],
        20,
        new DiscountPeriod(DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(12)),
        DateTime.UtcNow);

    public static readonly Discount ExplorerActiveDiscount = new(
        WellKnownUsers.Explorer,
        [ExplorerTourId],
        [new DiscountedProduct(ExplorerTourId, DiscountedProductKind.Tour, "Petrovaradin Fortress")],
        30,
        new DiscountPeriod(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(3)),
        DateTime.UtcNow.AddDays(-2));

    public static readonly Discount ExplorerEndedDiscount = new(
        WellKnownUsers.Explorer,
        [ExplorerTourId],
        [new DiscountedProduct(ExplorerTourId, DiscountedProductKind.Tour, "Petrovaradin Fortress")],
        10,
        new DiscountPeriod(DateTime.UtcNow.AddDays(-10), DateTime.UtcNow.AddDays(-5)),
        DateTime.UtcNow.AddDays(-11));

    public static readonly Discount SecondExplorerScheduledDiscount = new(
        WellKnownUsers.SecondExplorer,
        [SecondExplorerTourId],
        [new DiscountedProduct(SecondExplorerTourId, DiscountedProductKind.Tour, "Fruška Gora by Bike")],
        15,
        new DiscountPeriod(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(4)),
        DateTime.UtcNow);

    private static readonly Transaction FirstSale = WalletSeed.AuthorWalletWithSalesOfTwoToursNoLongerForSale.Transactions[0];

    public static readonly Discount EndedDiscountDuringTheFirstSale = new(
        WalletSeed.AuthorWalletWithSalesOfTwoToursNoLongerForSale.UserId,
        [FirstSale.EntityId!.Value],
        [new DiscountedProduct(FirstSale.EntityId!.Value, DiscountedProductKind.Tour, "Danube Quay")],
        20,
        new DiscountPeriod(FirstSale.CreatedAt.AddDays(-1), FirstSale.CreatedAt.AddDays(1)),
        FirstSale.CreatedAt.AddDays(-2));

    public static Discount[] All => [ExplorerScheduledDiscount, ExplorerActiveDiscount, ExplorerEndedDiscount, SecondExplorerScheduledDiscount, EndedDiscountDuringTheFirstSale];
}
