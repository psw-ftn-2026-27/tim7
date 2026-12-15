using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.DiscountManagement;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.DiscountManagement;

public class DiscountManagementQueryTests : BaseIntegrationTest
{
    public DiscountManagementQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_sees_only_his_own_discounts_with_their_status()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expected = DiscountSeed.All
            .Where(discount => discount.AuthorId == WellKnownUsers.Explorer)
            .Select(discount => new { discount.Id, Status = discount.StatusAt(DateTime.UtcNow) });

        var discounts = await client.GetFromJsonAsync<List<DiscountDto>>("/api/payment/discounts/mine", JsonOptions);

        discounts!.Select(discount => new { discount.Id, discount.Status }).Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Author_sees_how_often_the_tours_of_his_ended_discount_were_bought_during_it_and_in_an_equally_long_period_before_it()
    {
        var discount = DiscountSeed.ExplorerEndedDiscount;
        var client = Factory.CreateClientFor(discount.AuthorId, "explorer");
        var tourIds = discount.Products.Select(product => product.EntityId).ToList();
        var before = discount.Period.Preceding();
        var expectedDuring = PurchaseTokenSeed.All.Count(token =>
            tourIds.Contains(token.EntityId) && token.PurchasedAt >= discount.Period.Start && token.PurchasedAt < discount.Period.End);
        var expectedBefore = PurchaseTokenSeed.All.Count(token =>
            tourIds.Contains(token.EntityId) && token.PurchasedAt >= before.Start && token.PurchasedAt < before.End);

        var statistics = await client.GetFromJsonAsync<DiscountStatisticsDto>($"/api/payment/discounts/{discount.Id}/statistics", JsonOptions);

        statistics!.Products.Select(product => product.EntityId).Should().BeEquivalentTo(tourIds);
        statistics.During.PurchaseCount.Should().Be(expectedDuring);
        statistics.Before.PurchaseCount.Should().Be(expectedBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_discount_statistics()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/payment/discounts/{DiscountSeed.ExplorerEndedDiscount.Id}/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_discount_statistics()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/payment/discounts/{DiscountSeed.ExplorerEndedDiscount.Id}/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
