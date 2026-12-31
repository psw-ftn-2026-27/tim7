using System.Net;
using System.Net.Http.Json;
using Exploration.Contracts;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.PromotionSuggesting;
using Payment.Infrastructure.Persistence;
using Xunit;

namespace Payment.Tests.Integration.PromotionSuggesting;

public class VarijantaBDemoTuraTests : BaseIntegrationTest
{
    public VarijantaBDemoTuraTests(PaymentApiFactory factory) : base(factory) { }

    private async Task<TourForSaleDto> FindPaidDemoTourAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tours = await explorationApi.GetPublishedToursAsync("Plaćena šetnja kejom", 1, 1);
        return (await explorationApi.GetTourForSaleAsync(tours.Items.Single().TourId))!;
    }

    [Fact]
    public async Task Accepted_promotion_is_stored_as_a_discount()
    {
        var tour = await FindPaidDemoTourAsync();
        var client = Factory.CreateClientFor(tour.AuthorId, "explorer");

        var response = await client.PostAsJsonAsync("/api/payment/promotions", new AcceptPromotionDto([tour.TourId]));

        response.IsSuccessStatusCode.Should().BeTrue();
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.AuthorId == tour.AuthorId);
        stored.Products.Should().ContainSingle(product => product.EntityId == tour.TourId);
        stored.Percentage.Should().Be(50);
        (stored.Period.End - stored.Period.Start).Should().Be(TimeSpan.FromDays(14));
    }

    [Fact]
    public async Task Suggested_tour_has_its_original_and_discounted_price()
    {
        var tour = await FindPaidDemoTourAsync();
        var client = Factory.CreateClientFor(tour.AuthorId, "explorer");

        var suggestion = await client.GetFromJsonAsync<PromotionSuggestionDto>("/api/payment/promotions/suggestion?from=2026-11-01&to=2026-11-30", JsonOptions);

        suggestion!.SuggestedProducts.Should().Equal(new SuggestedProductDto(tour.TourId, tour.Name, 100, 50));
    }
}
