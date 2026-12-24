using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Domain.Jobs;
using Shared.Infrastructure.Jobs;
using Shared.IntegrationTests.Seeds;
using Xunit;

namespace Shared.IntegrationTests.Jobs;

public class JobSchedulerTests : BaseIntegrationTest
{
    public JobSchedulerTests(SharedApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Scheduling_a_waiting_key_again_leaves_one_waiting_job_at_the_new_time()
    {
        using var scope = Factory.Services.CreateScope();
        var scheduler = scope.ServiceProvider.GetRequiredService<JobScheduler>();
        var key = ScheduledJobSeed.WaitingTeamLock.Key;
        var newRunAt = new DateTime(2030, 1, 1, 8, 0, 0, DateTimeKind.Utc);

        await scheduler.ScheduleAsync(key.Kind, key.SubjectId, newRunAt);

        using var assertContext = Factory.CreateContext<JobsDbContext>();
        assertContext.ScheduledJobs
            .Where(job => job.Key.Kind == key.Kind && job.Key.SubjectId == key.SubjectId && job.Status == JobStatus.Waiting)
            .ToList()
            .Should().ContainSingle()
            .Which.RunAt.Should().Be(newRunAt);
    }
}
