using Payment.Domain.Tokens;
using Payment.Domain.Wallets;

namespace Payment.Tests.Integration.Seeds;

internal static class PurchaseTokenSeed
{
    private static readonly Guid EndedDiscountTourId = DiscountSeed.ExplorerEndedDiscount.Products[0].EntityId;
    private static readonly DateTime EndedDiscountStart = DiscountSeed.ExplorerEndedDiscount.Period.Start;
    private static readonly TimeSpan EndedDiscountLength = DiscountSeed.ExplorerEndedDiscount.Period.End - EndedDiscountStart;

    public static readonly PurchaseToken EndedDiscountTourBoughtAtDiscountStart = new(Guid.NewGuid(), EndedDiscountTourId, 100, EndedDiscountStart);

    public static readonly PurchaseToken EndedDiscountTourBoughtJustBeforeDiscountStart = new(Guid.NewGuid(), EndedDiscountTourId, 100, EndedDiscountStart.AddSeconds(-1));

    public static readonly PurchaseToken EndedDiscountTourBoughtBeforeThePrecedingPeriod = new(Guid.NewGuid(), EndedDiscountTourId, 100, EndedDiscountStart - EndedDiscountLength - TimeSpan.FromSeconds(1));

    public static readonly PurchaseToken TourOutsideEndedDiscountBoughtDuringIt = new(Guid.NewGuid(), Guid.NewGuid(), 100, EndedDiscountStart.AddDays(1));

    private static readonly Transaction FirstSale = WalletSeed.AuthorWalletWithSalesOfTwoToursNoLongerForSale.Transactions[0];
    private static readonly Transaction SecondSale = WalletSeed.AuthorWalletWithSalesOfTwoToursNoLongerForSale.Transactions[1];

    public static readonly PurchaseToken FirstSaleToken = new(Guid.NewGuid(), FirstSale.EntityId!.Value, FirstSale.Amount, FirstSale.CreatedAt);

    public static readonly PurchaseToken SecondSaleToken = new(Guid.NewGuid(), SecondSale.EntityId!.Value, SecondSale.Amount, SecondSale.CreatedAt);

    public static PurchaseToken[] All => [EndedDiscountTourBoughtAtDiscountStart, EndedDiscountTourBoughtJustBeforeDiscountStart, EndedDiscountTourBoughtBeforeThePrecedingPeriod, TourOutsideEndedDiscountBoughtDuringIt, FirstSaleToken, SecondSaleToken];
}
