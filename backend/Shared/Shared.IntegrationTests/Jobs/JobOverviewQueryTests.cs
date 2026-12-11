using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Domain;
using Shared.Infrastructure.Jobs;
using Shared.IntegrationTests.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.IntegrationTests.Jobs;

public class JobOverviewQueryTests : BaseIntegrationTest
{
    public JobOverviewQueryTests(SharedApiFactory factory) : base(factory) { }

    public static IEnumerable<object[]> Queries()
    {
        yield return ["/api/platform/jobs?group=Failed"];
        yield return [$"/api/platform/jobs/{ScheduledJobSeed.FailedForGood.Id}"];
    }

    [Fact]
    public async Task Succeeded_jobs_include_one_that_finished_yesterday_but_not_one_that_finished_more_than_seven_days_ago()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var jobs = await client.GetFromJsonAsync<PageResult<JobListItemDto>>(
            "/api/platform/jobs?group=Succeeded&page=1&pageSize=100", JsonOptions);

        var ids = jobs!.Items.Select(job => job.Id).ToList();
        ids.Should().Contain(ScheduledJobSeed.SucceededYesterday.Id);
        ids.Should().NotContain(ScheduledJobSeed.SucceededEightDaysAgo.Id);
    }

    [Theory]
    [MemberData(nameof(Queries))]
    public async Task Anonymous_user_cannot_see_the_jobs(string url)
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [MemberData(nameof(Queries))]
    public async Task Explorer_cannot_see_the_jobs(string url)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
