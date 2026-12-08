using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Domain.Jobs;
using Shared.Infrastructure.Jobs;
using Shared.IntegrationTests.Seeds;
using Xunit;

namespace Shared.IntegrationTests.Jobs;

public class JobRunnerTests : BaseIntegrationTest
{
    public JobRunnerTests(SharedApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Running_a_job_whose_handler_succeeds_records_the_success()
    {
        using var scope = Factory.Services.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<JobRunner>();
        var jobId = ScheduledJobSeed.DueJobWhoseHandlerSucceeds.Id;

        await runner.RunAsync(jobId);

        using var assertContext = Factory.CreateContext<JobsDbContext>();
        assertContext.ScheduledJobs.Single(job => job.Id == jobId).Status.Should().Be(JobStatus.Succeeded);
    }

    [Fact]
    public async Task Running_a_job_whose_handler_fails_records_an_attempt_with_the_error_and_the_job_still_waits()
    {
        using var scope = Factory.Services.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<JobRunner>();
        var jobId = ScheduledJobSeed.DueJobWhoseHandlerFails.Id;

        await runner.RunAsync(jobId);

        using var assertContext = Factory.CreateContext<JobsDbContext>();
        var job = assertContext.ScheduledJobs.Single(stored => stored.Id == jobId);
        job.Status.Should().Be(JobStatus.Waiting);
        job.Attempts.Should().ContainSingle().Which.Error.Should().NotBeNullOrWhiteSpace();
    }
}
