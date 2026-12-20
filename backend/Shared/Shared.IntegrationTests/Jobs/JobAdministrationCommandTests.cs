using System.Net;
using FluentAssertions;
using Shared.Domain.Jobs;
using Shared.Infrastructure.Jobs;
using Shared.IntegrationTests.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.IntegrationTests.Jobs;

public class JobAdministrationCommandTests : BaseIntegrationTest
{
    public JobAdministrationCommandTests(SharedApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Failed_job_retried_by_the_administrator_waits_again()
    {
        var jobId = ScheduledJobSeed.FailedForGood.Id;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/platform/jobs/{jobId}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        assertContext.ScheduledJobs.Single(job => job.Id == jobId).Status.Should().Be(JobStatus.Waiting);
    }

    [Fact]
    public async Task Anonymous_user_cannot_retry_a_job()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/platform/jobs/{ScheduledJobSeed.FailedForGood.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_retry_a_job()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/platform/jobs/{ScheduledJobSeed.FailedForGood.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
