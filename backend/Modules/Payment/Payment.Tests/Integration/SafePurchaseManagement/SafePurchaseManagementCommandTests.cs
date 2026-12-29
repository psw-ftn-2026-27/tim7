using System.Net;
using FluentAssertions;
using Payment.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.SafePurchaseManagement;

public class SafePurchaseManagementCommandTests : BaseIntegrationTest
{
    public SafePurchaseManagementCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Safe_purchase_cannot_be_turned_on_for_a_tour_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var optionCountBefore = arrangeContext.SafePurchaseOptions.Count();

        var response = await client.PostAsync($"/api/payment/safe-purchase-tours/{Guid.NewGuid()}/turn-on", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.SafePurchaseOptions.Count().Should().Be(optionCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_turn_on_safe_purchase()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/safe-purchase-tours/{Guid.NewGuid()}/turn-on", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_turn_on_safe_purchase()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/safe-purchase-tours/{Guid.NewGuid()}/turn-on", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_turn_off_safe_purchase()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/safe-purchase-tours/{Guid.NewGuid()}/turn-off", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_turn_off_safe_purchase()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/safe-purchase-tours/{Guid.NewGuid()}/turn-off", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
