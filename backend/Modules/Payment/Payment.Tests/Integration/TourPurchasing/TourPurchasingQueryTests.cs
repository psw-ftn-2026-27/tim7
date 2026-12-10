using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.TourPurchasing;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.TourPurchasing;

public class TourPurchasingQueryTests : BaseIntegrationTest
{
    public TourPurchasingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tour_from_an_active_discount_that_is_no_longer_for_sale_is_left_out_of_the_discounted_tours()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tourId = DiscountSeed.ExplorerActiveDiscount.Products[0].EntityId;

        var tours = await client.GetFromJsonAsync<List<DiscountedTourDto>>("/api/payment/discounted-tours", JsonOptions);

        tours!.Select(tour => tour.TourId).Should().NotContain(tourId);
    }
}
