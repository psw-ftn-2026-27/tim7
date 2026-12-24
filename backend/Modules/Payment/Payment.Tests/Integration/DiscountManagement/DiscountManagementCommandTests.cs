using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.DiscountManagement;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.DiscountManagement;

public class DiscountManagementCommandTests : BaseIntegrationTest
{
    public DiscountManagementCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_ends_his_active_discount_early_and_the_stored_end_is_the_present_moment()
    {
        var discount = DiscountSeed.ExplorerActiveDiscount;
        var client = Factory.CreateClientFor(discount.AuthorId, "explorer");
        var before = DateTime.UtcNow;

        var response = await client.PostAsync($"/api/payment/discounts/{discount.Id}/early-end", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(stored => stored.Id == discount.Id);
        stored.Period.End.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public async Task Author_ends_his_active_discount_early_and_the_items_of_its_tours_in_carts_have_the_original_price_at_once()
    {
        var discount = DiscountSeed.ExplorerActiveDiscount;
        var cart = ShoppingCartSeed.CartWithTourOnActiveDiscount;
        var client = Factory.CreateClientFor(discount.AuthorId, "explorer");

        var response = await client.PostAsync($"/api/payment/discounts/{discount.Id}/early-end", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var storedCart = assertContext.ShoppingCarts.Single(stored => stored.Id == cart.Id);
        storedCart.Items.Should().ContainSingle(item => item.EntityId == discount.Products[0].EntityId && item.DiscountedPrice == null);
        storedCart.TotalPrice().Should().Be(cart.Items[0].OriginalPrice);
    }

    [Fact]
    public async Task Anonymous_user_cannot_create_a_discount()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/payment/discounts", ValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_create_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/payment/discounts", ValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_discount()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{DiscountSeed.ExplorerScheduledDiscount.Id}", ValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_change_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{DiscountSeed.ExplorerScheduledDiscount.Id}", ValidInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_discount()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/payment/discounts/{DiscountSeed.ExplorerScheduledDiscount.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_delete_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/payment/discounts/{DiscountSeed.ExplorerScheduledDiscount.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_end_a_discount_early()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/discounts/{DiscountSeed.ExplorerActiveDiscount.Id}/early-end", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_end_a_discount_early()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/discounts/{DiscountSeed.ExplorerActiveDiscount.Id}/early-end", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static DiscountInputDto ValidInput()
    {
        return new DiscountInputDto([Guid.NewGuid()], 20, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
    }
}
