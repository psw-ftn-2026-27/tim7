using Payment.Domain.Wallets;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class WalletSeed
{
    public static readonly Wallet ExplorerWallet = new(WellKnownUsers.Explorer);

    public static readonly Wallet FundedWallet = new(DemoUsers.Explorer2);

    public static readonly Wallet DemoExplorerEmptyWallet = new(DemoUsers.Explorer1);

    public static readonly Wallet WalletWithReversedAndActiveDeposits = new(Guid.NewGuid());

    public static readonly Wallet WalletFundedByDemoAdministrator = new(Guid.NewGuid());

    public static readonly Wallet WalletWithReversedTopUpDeposit = new(Guid.NewGuid());

    public static readonly Wallet AuthorWalletWithSalesOfTwoToursNoLongerForSale = new(Guid.NewGuid());

    static WalletSeed()
    {
        FundedWallet.Deposit(WellKnownUsers.Administrator, 50);

        WalletWithReversedAndActiveDeposits.Deposit(WellKnownUsers.Administrator, 30);
        WalletWithReversedAndActiveDeposits.Deposit(WellKnownUsers.Administrator, 20);
        WalletWithReversedAndActiveDeposits.ReverseDeposit(WalletWithReversedAndActiveDeposits.Transactions[0].Id, DateTime.UtcNow);

        WalletFundedByDemoAdministrator.Deposit(DemoUsers.Administrator, 40);

        WalletWithReversedTopUpDeposit.Deposit(WellKnownUsers.Administrator, 25);
        WalletWithReversedTopUpDeposit.ReverseDeposit(WalletWithReversedTopUpDeposit.Transactions[0].Id, DateTime.UtcNow);

        AuthorWalletWithSalesOfTwoToursNoLongerForSale.Earn(Guid.NewGuid(), 80, new DateTime(2026, 11, 3, 10, 0, 0, DateTimeKind.Utc));
        AuthorWalletWithSalesOfTwoToursNoLongerForSale.Earn(Guid.NewGuid(), 50, new DateTime(2026, 11, 12, 10, 0, 0, DateTimeKind.Utc));
    }

    public static Wallet[] All => [ExplorerWallet, FundedWallet, DemoExplorerEmptyWallet, WalletWithReversedAndActiveDeposits, WalletFundedByDemoAdministrator, WalletWithReversedTopUpDeposit, AuthorWalletWithSalesOfTwoToursNoLongerForSale];
}
