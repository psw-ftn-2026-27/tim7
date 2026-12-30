using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.SalesAnalytics;
using Payment.Domain.Wallets;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.SalesAnalytics;

public class SalesAnalyticsQueryTests : BaseIntegrationTest
{
    private const string AnalyticsUrl = "/api/payment/sales-analytics?from=2026-11-01&to=2026-11-30";
    private const string ProductsUrl = "/api/payment/sales-analytics/products";

    private static readonly Wallet AuthorWallet = WalletSeed.AuthorWalletWithSalesOfTwoToursNoLongerForSale;

    public SalesAnalyticsQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_sees_the_sales_of_all_his_products_even_when_they_are_no_longer_for_sale()
    {
        var client = Factory.CreateClientFor(AuthorWallet.UserId, "explorer");

        var analytics = await client.GetFromJsonAsync<SalesAnalyticsDto>(AnalyticsUrl, JsonOptions);

        analytics!.SaleCount.Should().Be(AuthorWallet.Transactions.Count);
        analytics.Revenue.Should().Be(AuthorWallet.Transactions.Sum(sale => sale.Amount));
        analytics.BuyerCount.Should().Be(AuthorWallet.Transactions.Count);
        analytics.DiscountShare.Should().Be(50);
        analytics.WeeklyRevenues.Sum(weekly => weekly.Revenue).Should().Be(analytics.Revenue);
    }

    [Fact]
    public async Task Author_sees_only_the_sales_of_the_chosen_product()
    {
        var client = Factory.CreateClientFor(AuthorWallet.UserId, "explorer");
        var sale = AuthorWallet.Transactions[1];

        var analytics = await client.GetFromJsonAsync<SalesAnalyticsDto>($"{AnalyticsUrl}&productId={sale.EntityId}", JsonOptions);

        analytics!.SaleCount.Should().Be(1);
        analytics.Revenue.Should().Be(sale.Amount);
        analytics.BuyerCount.Should().Be(1);
        analytics.DiscountShare.Should().Be(0);
    }

    [Fact]
    public async Task Author_cannot_see_the_sales_of_another_authors_product()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"{AnalyticsUrl}&productId={AuthorWallet.Transactions[0].EntityId}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Sold_products_that_are_no_longer_for_sale_are_listed_and_marked()
    {
        var client = Factory.CreateClientFor(AuthorWallet.UserId, "explorer");
        var expected = AuthorWallet.Transactions.Select(sale => new { EntityId = sale.EntityId!.Value, IsForSale = false });

        var products = await client.GetFromJsonAsync<List<AuthorProductDto>>(ProductsUrl, JsonOptions);

        products!.Select(product => new { product.EntityId, product.IsForSale }).Should().BeEquivalentTo(expected);
    }

    [Theory]
    [InlineData(AnalyticsUrl)]
    [InlineData(ProductsUrl)]
    public async Task Anonymous_user_cannot_see_sales_analytics(string url)
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData(AnalyticsUrl)]
    [InlineData(ProductsUrl)]
    public async Task Administrator_cannot_see_sales_analytics(string url)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
