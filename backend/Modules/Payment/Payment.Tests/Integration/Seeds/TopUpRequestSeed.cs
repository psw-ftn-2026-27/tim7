using Payment.Domain.TopUpRequests;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class TopUpRequestSeed
{
    public static readonly TopUpRequest ExplorerPendingRequestFromWallet = new(WellKnownUsers.Explorer, 20, null, DateTime.UtcNow.AddHours(-2));

    public static readonly TopUpRequest ExplorerPendingRequestForTour = new(WellKnownUsers.Explorer, 40, new RequestedTour(Guid.NewGuid(), "Petrovaradin Fortress", 60), DateTime.UtcNow.AddHours(-1));

    public static readonly TopUpRequest SecondExplorerPendingRequest = new(WellKnownUsers.SecondExplorer, 15, null, DateTime.UtcNow.AddHours(-3));

    public static readonly TopUpRequest ApprovedRequestWithReversedDeposit = new(WalletSeed.WalletWithReversedTopUpDeposit.UserId, 25, null, DateTime.UtcNow.AddHours(-5));

    public static readonly TopUpRequest RejectedRequest = new(WalletSeed.WalletWithReversedTopUpDeposit.UserId, 500, null, DateTime.UtcNow.AddHours(-4));

    static TopUpRequestSeed()
    {
        ApprovedRequestWithReversedDeposit.Approve(WellKnownUsers.Administrator, WalletSeed.WalletWithReversedTopUpDeposit.Transactions[0].Id, DateTime.UtcNow);

        RejectedRequest.Reject(WellKnownUsers.Administrator, "The amount is larger than any tour price.", DateTime.UtcNow);
    }

    public static TopUpRequest[] All => [ExplorerPendingRequestFromWallet, ExplorerPendingRequestForTour, SecondExplorerPendingRequest, ApprovedRequestWithReversedDeposit, RejectedRequest];
}
