using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Payment.Application.TopUpReviewing;
using Payment.Domain.TopUpRequests;
using Payment.Domain.Wallets;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.TopUpReviewing;

public class TopUpReviewingCommandTests : BaseIntegrationTest
{
    public TopUpReviewingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Approval_stores_the_approved_request_and_the_deposit_in_the_wallet_of_the_user()
    {
        var request = TopUpRequestSeed.ExplorerPendingRequestFromWallet;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/top-up-requests/{request.Id}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.TopUpRequests.Single(stored => stored.Id == request.Id);
        stored.Status.Should().Be(TopUpRequestStatus.Approved);
        stored.Decision!.AdministratorId.Should().Be(WellKnownUsers.Administrator);
        var wallet = assertContext.Wallets.Include(wallet => wallet.Transactions).Single(wallet => wallet.UserId == request.UserId);
        var deposit = wallet.Transactions.Single(transaction => transaction.Id == stored.Decision.DepositId);
        deposit.Amount.Should().Be(request.Amount);
        deposit.AdministratorId.Should().Be(WellKnownUsers.Administrator);
    }

    [Fact]
    public async Task Rejection_stores_the_rejected_request_with_the_reason()
    {
        var request = TopUpRequestSeed.SecondExplorerPendingRequest;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync($"/api/payment/top-up-requests/{request.Id}/rejection", new RejectRequestDto("Buy a cheaper tour first."));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.TopUpRequests.Single(stored => stored.Id == request.Id);
        stored.Status.Should().Be(TopUpRequestStatus.Rejected);
        stored.Decision!.AdministratorId.Should().Be(WellKnownUsers.Administrator);
        stored.Decision.RejectionReason.Should().Be("Buy a cheaper tour first.");
    }

    [Fact]
    public async Task Approval_of_a_request_that_is_no_longer_pending_is_rejected_and_nothing_is_deposited()
    {
        var request = TopUpRequestSeed.RejectedRequest;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var transactionCountBefore = arrangeContext.Set<Transaction>().Count();

        var response = await client.PostAsync($"/api/payment/top-up-requests/{request.Id}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.TopUpRequests.Single(stored => stored.Id == request.Id).Status.Should().Be(TopUpRequestStatus.Rejected);
        assertContext.Set<Transaction>().Count().Should().Be(transactionCountBefore);
    }

    [Fact]
    public async Task Approval_of_a_request_that_does_not_exist_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var transactionCountBefore = arrangeContext.Set<Transaction>().Count();
        var walletCountBefore = arrangeContext.Wallets.Count();

        var response = await client.PostAsync($"/api/payment/top-up-requests/{Guid.NewGuid()}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Set<Transaction>().Count().Should().Be(transactionCountBefore);
        assertContext.Wallets.Count().Should().Be(walletCountBefore);
    }

    [Fact]
    public async Task Rejection_of_a_request_that_does_not_exist_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var decidedCountBefore = arrangeContext.TopUpRequests.Count(request => request.Decision != null);

        var response = await client.PostAsJsonAsync($"/api/payment/top-up-requests/{Guid.NewGuid()}/rejection", new RejectRequestDto("Too much."));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.TopUpRequests.Count(request => request.Decision != null).Should().Be(decidedCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_approve_a_request()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/top-up-requests/{TopUpRequestSeed.ExplorerPendingRequestFromWallet.Id}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_approve_a_request()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/payment/top-up-requests/{TopUpRequestSeed.ExplorerPendingRequestFromWallet.Id}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_reject_a_request()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/payment/top-up-requests/{TopUpRequestSeed.ExplorerPendingRequestFromWallet.Id}/rejection", new RejectRequestDto("Too much."));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_reject_a_request()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"/api/payment/top-up-requests/{TopUpRequestSeed.ExplorerPendingRequestFromWallet.Id}/rejection", new RejectRequestDto("Too much."));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
