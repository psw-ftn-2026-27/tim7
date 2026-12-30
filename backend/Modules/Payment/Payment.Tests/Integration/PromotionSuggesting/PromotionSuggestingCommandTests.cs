using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.PromotionSuggesting;
using Payment.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.PromotionSuggesting;

public class PromotionSuggestingCommandTests : BaseIntegrationTest
{
    private const string PromotionsUrl = "/api/payment/promotions";

    public PromotionSuggestingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Promotion_of_a_tour_that_is_not_for_sale_is_rejected_and_no_discount_is_stored()
    {
        var tourId = Guid.NewGuid();
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync(PromotionsUrl, new AcceptPromotionDto([tourId]));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Any(discount => discount.Products.Any(product => product.EntityId == tourId)).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_accept_a_promotion()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(PromotionsUrl, new AcceptPromotionDto([Guid.NewGuid()]));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_accept_a_promotion()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(PromotionsUrl, new AcceptPromotionDto([Guid.NewGuid()]));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
