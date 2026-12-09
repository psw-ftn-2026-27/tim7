using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Xunit;

namespace Shared.UnitTests.Jobs;

public class ManualJobRetryTests
{
    [Fact]
    public void Failed_job_is_not_retried_while_a_new_job_with_the_same_key_waits()
    {
        var key = new JobKey("team-lock", Guid.NewGuid().ToString());
        var failedJob = FailedJob(key);
        var waitingJob = new ScheduledJob(key, DateTime.UtcNow.AddHours(1));

        var retrying = () => ManualJobRetry.Retry(failedJob, waitingJob, DateTime.UtcNow);

        retrying.Should().Throw<DomainException>();
        failedJob.Status.Should().Be(JobStatus.Failed);
    }

    private static ScheduledJob FailedJob(JobKey key)
    {
        var job = new ScheduledJob(key, DateTime.UtcNow);
        job.Fail("first", DateTime.UtcNow);
        job.Fail("second", DateTime.UtcNow);
        job.Fail("third", DateTime.UtcNow);
        job.Fail("fourth", DateTime.UtcNow);
        return job;
    }
}
