using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.TopUpRequesting;
using Payment.Domain.TopUpRequests;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.TopUpRequesting;

public class TopUpRequestingCommandTests : BaseIntegrationTest
{
    public TopUpRequestingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Request_sent_from_the_wallet_is_stored_as_pending()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync("/api/payment/top-up-requests", new RequestTopUpDto(30, null));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var requestId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.TopUpRequests.Single(request => request.Id == requestId);
        stored.UserId.Should().Be(WellKnownUsers.Explorer);
        stored.Amount.Should().Be(30);
        stored.RequestedTour.Should().BeNull();
        stored.Status.Should().Be(TopUpRequestStatus.Pending);
    }

    [Fact]
    public async Task Request_for_a_tour_that_does_not_exist_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var requestCountBefore = arrangeContext.TopUpRequests.Count();

        var response = await client.PostAsJsonAsync("/api/payment/top-up-requests", new RequestTopUpDto(30, Guid.NewGuid()));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.TopUpRequests.Count().Should().Be(requestCountBefore);
    }

    [Fact]
    public async Task Explorer_withdraws_his_pending_request_and_it_is_stored_as_withdrawn()
    {
        var request = TopUpRequestSeed.ExplorerPendingRequestFromWallet;
        var client = Factory.CreateClientFor(request.UserId, "explorer");

        var response = await client.PostAsync($"/api/payment/top-up-requests/{request.Id}/withdrawal", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.TopUpRequests.Single(stored => stored.Id == request.Id).Status.Should().Be(TopUpRequestStatus.Withdrawn);
    }

    [Fact]
    public async Task Anonymous_user_cannot_request_a_top_up()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/payment/top-up-requests", new RequestTopUpDto(30, null));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_request_a_top_up()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/payment/top-up-requests", new RequestTopUpDto(30, null));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_withdraw_a_top_up_request()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/top-up-requests/{TopUpRequestSeed.ExplorerPendingRequestFromWallet.Id}/withdrawal", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_withdraw_a_top_up_request()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/top-up-requests/{TopUpRequestSeed.ExplorerPendingRequestFromWallet.Id}/withdrawal", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
