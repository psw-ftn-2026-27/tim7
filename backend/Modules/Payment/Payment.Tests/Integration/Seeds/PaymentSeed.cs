namespace Payment.Tests.Integration.Seeds;

internal static class PaymentSeed
{
    public static object[] All => [.. WalletSeed.All, .. ShoppingCartSeed.All, .. TopUpRequestSeed.All, .. DiscountSeed.All, .. PurchaseTokenSeed.All, .. SafePurchaseSeed.All];
}
