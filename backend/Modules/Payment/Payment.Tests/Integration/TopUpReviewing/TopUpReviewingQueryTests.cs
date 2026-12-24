using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.TopUpReviewing;
using Payment.Domain.TopUpRequests;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.TopUpReviewing;

public class TopUpReviewingQueryTests : BaseIntegrationTest
{
    public TopUpReviewingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Queue_contains_only_pending_requests_oldest_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var expectedIds = TopUpRequestSeed.All
            .Where(request => request.Status == TopUpRequestStatus.Pending)
            .OrderBy(request => request.CreatedAt)
            .Select(request => request.Id);

        var requests = await client.GetFromJsonAsync<List<PendingTopUpRequestDto>>("/api/payment/top-up-requests/pending", JsonOptions);

        requests!.Select(request => request.Id).Should().Equal(expectedIds);
    }
}
