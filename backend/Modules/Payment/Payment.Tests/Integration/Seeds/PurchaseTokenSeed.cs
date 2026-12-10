using Payment.Domain.Tokens;

namespace Payment.Tests.Integration.Seeds;

internal static class PurchaseTokenSeed
{
    private static readonly Guid EndedDiscountTourId = DiscountSeed.ExplorerEndedDiscount.Products[0].EntityId;
    private static readonly DateTime EndedDiscountStart = DiscountSeed.ExplorerEndedDiscount.Period.Start;
    private static readonly TimeSpan EndedDiscountLength = DiscountSeed.ExplorerEndedDiscount.Period.End - EndedDiscountStart;

    public static readonly PurchaseToken EndedDiscountTourBoughtAtDiscountStart = new(Guid.NewGuid(), EndedDiscountTourId, EndedDiscountStart);

    public static readonly PurchaseToken EndedDiscountTourBoughtJustBeforeDiscountStart = new(Guid.NewGuid(), EndedDiscountTourId, EndedDiscountStart.AddSeconds(-1));

    public static readonly PurchaseToken EndedDiscountTourBoughtBeforeThePrecedingPeriod = new(Guid.NewGuid(), EndedDiscountTourId, EndedDiscountStart - EndedDiscountLength - TimeSpan.FromSeconds(1));

    public static readonly PurchaseToken TourOutsideEndedDiscountBoughtDuringIt = new(Guid.NewGuid(), Guid.NewGuid(), EndedDiscountStart.AddDays(1));

    public static PurchaseToken[] All => [EndedDiscountTourBoughtAtDiscountStart, EndedDiscountTourBoughtJustBeforeDiscountStart, EndedDiscountTourBoughtBeforeThePrecedingPeriod, TourOutsideEndedDiscountBoughtDuringIt];
}
