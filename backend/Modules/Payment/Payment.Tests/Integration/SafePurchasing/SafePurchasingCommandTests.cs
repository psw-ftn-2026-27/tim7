using System.Net;
using Exploration.Contracts;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Payment.Domain.SafePurchases;
using Payment.Domain.Wallets;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.SafePurchasing;

public class SafePurchasingCommandTests : BaseIntegrationTest
{
    public SafePurchasingCommandTests(PaymentApiFactory factory) : base(factory) { }

    // An abandonment asks Exploration for the progress, so the purchase needs a real tour. The IDs of the demo tours
    // are generated at startup, so this state is seeded here and not in a static seed class.
    private async Task<SafePurchase> SeedOngoingPurchaseOfDemoTourAsync(DateTime boughtAt)
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tours = await explorationApi.GetPublishedToursAsync("Petrovaradinskom tvrđavom", 1, 1);
        var tour = (await explorationApi.GetTourForSaleAsync(tours.Items.Single().TourId))!;

        var purchase = new SafePurchase(WellKnownUsers.Explorer, tour.TourId, tour.AuthorId, 100, boughtAt);
        var buyerWallet = new Wallet(purchase.BuyerId);
        buyerWallet.Deposit(WellKnownUsers.Administrator, 100);
        buyerWallet.Spend(purchase.TourId, purchase.MinimumPrice, boughtAt);
        buyerWallet.Reserve(purchase.TourId, purchase.FullPrice - purchase.MinimumPrice);
        var authorWallet = new Wallet(purchase.AuthorId);
        authorWallet.Earn(purchase.TourId, purchase.MinimumPrice, boughtAt);

        Factory.Reseed<PaymentDbContext>([purchase, buyerWallet, authorWallet]);
        return purchase;
    }

    [Fact]
    public async Task Tourist_who_abandons_a_safe_purchase_pays_the_final_price_and_has_no_reservation_left()
    {
        var purchase = await SeedOngoingPurchaseOfDemoTourAsync(DateTime.UtcNow.AddDays(-1));
        var client = Factory.CreateClientFor(purchase.BuyerId, "explorer");

        var response = await client.PostAsync($"/api/payment/safe-purchases/{purchase.TourId}/abandonment", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.SafePurchases.Single(stored => stored.Id == purchase.Id);
        stored.Outcome.Should().Be(SafePurchaseOutcome.Abandoned);
        stored.FinalPrice.Should().Be(30);
        var buyerWallet = assertContext.Wallets.Include(wallet => wallet.Transactions).Single(wallet => wallet.UserId == purchase.BuyerId);
        buyerWallet.Reservations.Should().BeEmpty();
        buyerWallet.AvailableBalance().Should().Be(70);
    }

    [Fact]
    public async Task Safe_purchase_cannot_be_abandoned_after_its_deadline()
    {
        var purchase = await SeedOngoingPurchaseOfDemoTourAsync(DateTime.UtcNow.AddDays(-15));
        var client = Factory.CreateClientFor(purchase.BuyerId, "explorer");

        var response = await client.PostAsync($"/api/payment/safe-purchases/{purchase.TourId}/abandonment", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.SafePurchases.Single(stored => stored.Id == purchase.Id).Outcome.Should().BeNull();
        assertContext.Wallets.Single(wallet => wallet.UserId == purchase.BuyerId).Reservations.Should().ContainSingle();
    }

    [Fact]
    public async Task Safe_purchase_that_does_not_exist_cannot_be_abandoned()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/payment/safe-purchases/{Guid.NewGuid()}/abandonment", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Tour_that_does_not_exist_cannot_be_bought_safely()
    {
        var client = Factory.CreateClientFor(DemoUsers.Explorer2, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var purchaseCountBefore = arrangeContext.SafePurchases.Count();
        var walletCountBefore = arrangeContext.Wallets.Count();

        var response = await client.PostAsync($"/api/payment/safe-purchases/{Guid.NewGuid()}", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.SafePurchases.Count().Should().Be(purchaseCountBefore);
        assertContext.Wallets.Count().Should().Be(walletCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_buy_a_tour_safely()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/safe-purchases/{Guid.NewGuid()}", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_buy_a_tour_safely()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/safe-purchases/{Guid.NewGuid()}", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_abandon_a_safe_purchase()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/safe-purchases/{Guid.NewGuid()}/abandonment", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_abandon_a_safe_purchase()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/safe-purchases/{Guid.NewGuid()}/abandonment", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
