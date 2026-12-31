using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Exploration.Contracts;
using FluentAssertions;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.PromotionSuggesting;
using Payment.Infrastructure.Persistence;
using Xunit;

namespace Payment.Tests.Integration.PromotionSuggesting;

public class VarijantaALaznaZamenaTests : BaseIntegrationTest
{
    private static readonly TourForSaleDto Tour = new(Guid.NewGuid(), "Paid tour", Guid.NewGuid(), false, 100, true);

    public VarijantaALaznaZamenaTests(PaymentApiFactory factory) : base(factory) { }

    private HttpClient CreateAuthorClient()
    {
        var application = Factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddScoped<IExplorationApi>(_ => new FakeExplorationApi(Tour))));
        var client = application.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Factory.CreateAccessToken(Tour.AuthorId, "explorer"));
        return client;
    }

    [Fact]
    public async Task Accepted_promotion_is_stored_as_a_discount()
    {
        var client = CreateAuthorClient();

        var response = await client.PostAsJsonAsync("/api/payment/promotions", new AcceptPromotionDto([Tour.TourId]));

        response.IsSuccessStatusCode.Should().BeTrue();
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.AuthorId == Tour.AuthorId);
        stored.Products.Should().ContainSingle(product => product.EntityId == Tour.TourId);
        stored.Percentage.Should().Be(50);
        (stored.Period.End - stored.Period.Start).Should().Be(TimeSpan.FromDays(14));
    }

    [Fact]
    public async Task Suggested_tour_has_its_original_and_discounted_price()
    {
        var client = CreateAuthorClient();

        var suggestion = await client.GetFromJsonAsync<PromotionSuggestionDto>("/api/payment/promotions/suggestion?from=2026-11-01&to=2026-11-30", JsonOptions);

        suggestion!.SuggestedProducts.Should().Equal(new SuggestedProductDto(Tour.TourId, Tour.Name, 100, 50));
    }

    private sealed class FakeExplorationApi(TourForSaleDto tour) : IExplorationApi
    {
        public Task<List<TourForSaleDto>> GetToursForSaleByAuthorAsync(Guid authorId) => Task.FromResult(authorId == tour.AuthorId ? new List<TourForSaleDto> { tour } : []);
        public Task<TourForSaleDto?> GetTourForSaleAsync(Guid tourId) => throw new NotSupportedException();
        public Task<TourSummaryPage> GetPublishedToursAsync(string? name, int page, int pageSize) => throw new NotSupportedException();
        public Task<List<TourSummaryDto>> GetToursByIdsAsync(List<Guid> tourIds) => throw new NotSupportedException();
        public Task<TouristProgressDto?> GetTouristProgressAsync(Guid touristId, Guid tourId, DateTime until) => throw new NotSupportedException();
    }
}
