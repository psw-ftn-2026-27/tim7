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

    [Fact]
    public async Task Explorer_sees_the_rejection_reason_and_the_reversed_deposit_next_to_his_requests()
    {
        var client = Factory.CreateClientFor(WalletSeed.WalletWithReversedTopUpDeposit.UserId, "explorer");

        var requests = await client.GetFromJsonAsync<List<TopUpRequestDto>>("/api/payment/top-up-requests/mine", JsonOptions);

        requests.Should().Contain(request => request.Id == TopUpRequestSeed.RejectedRequest.Id
            && request.RejectionReason == "The amount is larger than any tour price."
            && !request.IsDepositReversed);
        requests.Should().Contain(request => request.Id == TopUpRequestSeed.ApprovedRequestWithReversedDeposit.Id
            && request.RejectionReason == null
            && request.IsDepositReversed);
    }
}
