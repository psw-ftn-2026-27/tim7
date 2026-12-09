using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.TopUpRequesting;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.TopUpRequesting;

public class TopUpRequestingQueryTests : BaseIntegrationTest
{
    public TopUpRequestingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_sees_only_his_own_requests()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = TopUpRequestSeed.All.Where(request => request.UserId == WellKnownUsers.Explorer).Select(request => request.Id);

        var requests = await client.GetFromJsonAsync<List<TopUpRequestDto>>("/api/payment/top-up-requests/mine", JsonOptions);

        requests!.Select(request => request.Id).Should().BeEquivalentTo(expectedIds);
    }
}
