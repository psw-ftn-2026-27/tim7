using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.PromotionSuggesting;
using Payment.Domain.Promotions;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.PromotionSuggesting;

public class PromotionSuggestingQueryTests : BaseIntegrationTest
{
    private const string SuggestionUrl = "/api/payment/promotions/suggestion?from=2026-11-01&to=2026-11-30";

    public PromotionSuggestingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_without_tours_for_sale_gets_the_reason_instead_of_a_suggestion()
    {
        var authorId = WalletSeed.AuthorWalletWithSalesOfTwoToursNoLongerForSale.UserId;
        var client = Factory.CreateClientFor(authorId, "explorer");

        var suggestion = await client.GetFromJsonAsync<PromotionSuggestionDto>(SuggestionUrl, JsonOptions);

        suggestion!.NoSuggestionReason.Should().Be(NoSuggestionReason.NothingForSale);
        suggestion.LeastSoldProducts.Should().BeEmpty();
        suggestion.SuggestedProducts.Should().BeEmpty();
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_a_promotion_suggestion()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(SuggestionUrl);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_a_promotion_suggestion()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(SuggestionUrl);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
