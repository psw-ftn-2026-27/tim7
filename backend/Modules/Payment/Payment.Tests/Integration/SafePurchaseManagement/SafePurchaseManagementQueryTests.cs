using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.SafePurchaseManagement;
using Payment.Domain.SafePurchases;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.SafePurchaseManagement;

public class SafePurchaseManagementQueryTests : BaseIntegrationTest
{
    public SafePurchaseManagementQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_without_tours_for_sale_sees_the_terms_and_no_tours()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var result = await client.GetFromJsonAsync<SafePurchaseToursDto>("/api/payment/safe-purchase-tours/mine", JsonOptions);

        result!.MinimumPricePercentage.Should().Be(SafePurchaseOption.MinimumPricePercentage);
        result.DeadlineInDays.Should().Be(SafePurchaseOption.DeadlineInDays);
        result.Tours.Should().BeEmpty();
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_safe_purchase_tours()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/payment/safe-purchase-tours/mine");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_safe_purchase_tours()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/payment/safe-purchase-tours/mine");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
