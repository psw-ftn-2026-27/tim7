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
}
