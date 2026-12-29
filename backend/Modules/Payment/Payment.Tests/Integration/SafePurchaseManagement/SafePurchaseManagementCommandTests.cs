using System.Net;
using Exploration.Contracts;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Payment.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.SafePurchaseManagement;

public class SafePurchaseManagementCommandTests : BaseIntegrationTest
{
    public SafePurchaseManagementCommandTests(PaymentApiFactory factory) : base(factory) { }

    // Exploration seeds its demo tours in development, all of them free and with IDs generated at startup,
    // so the test reads one through the contract, as Payment itself does.
    private async Task<TourForSaleDto> FindFreeDemoTourAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tours = await explorationApi.GetPublishedToursAsync("Petrovaradinskom tvrđavom", 1, 1);
        return (await explorationApi.GetTourForSaleAsync(tours.Items.Single().TourId))!;
    }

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
    public async Task Author_cannot_turn_on_safe_purchase_for_a_free_tour()
    {
        var tour = await FindFreeDemoTourAsync();
        var client = Factory.CreateClientFor(tour.AuthorId, "explorer");

        var response = await client.PostAsync($"/api/payment/safe-purchase-tours/{tour.TourId}/turn-on", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.SafePurchaseOptions.Any(option => option.TourId == tour.TourId).Should().BeFalse();
    }

    [Fact]
    public async Task Author_cannot_turn_off_safe_purchase_that_was_never_turned_on()
    {
        var tour = await FindFreeDemoTourAsync();
        var client = Factory.CreateClientFor(tour.AuthorId, "explorer");

        var response = await client.PostAsync($"/api/payment/safe-purchase-tours/{tour.TourId}/turn-off", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.SafePurchaseOptions.Any(option => option.TourId == tour.TourId).Should().BeFalse();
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
