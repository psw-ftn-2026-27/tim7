using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Xunit;

namespace Shared.UnitTests.Jobs;

public class ScheduledJobTests
{
    [Fact]
    public void Job_that_failed_three_times_still_waits_and_fails_for_good_on_the_fourth_failure()
    {
        var job = FailedThreeTimes();
        var statusAfterThreeFailures = job.Status;

        job.Fail("fourth", DateTime.UtcNow);

        statusAfterThreeFailures.Should().Be(JobStatus.Waiting);
        job.Status.Should().Be(JobStatus.Failed);
        job.Attempts.Should().HaveCount(4);
    }

    [Fact]
    public void Job_that_succeeded_cannot_succeed_again()
    {
        var job = WaitingJob();
        job.Succeed(DateTime.UtcNow);

        var succeedingAgain = () => job.Succeed(DateTime.UtcNow);

        succeedingAgain.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(JobStatus.Succeeded)]
    [InlineData(JobStatus.Failed)]
    [InlineData(JobStatus.Cancelled)]
    public void Job_that_no_longer_waits_cannot_be_moved(JobStatus status)
    {
        var job = JobThatEndedAs(status);

        var moving = () => job.Reschedule(DateTime.UtcNow.AddHours(1));

        moving.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(JobStatus.Succeeded)]
    [InlineData(JobStatus.Failed)]
    [InlineData(JobStatus.Cancelled)]
    public void Job_that_no_longer_waits_cannot_be_cancelled(JobStatus status)
    {
        var job = JobThatEndedAs(status);

        var cancelling = () => job.Cancel();

        cancelling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Failed_job_that_is_retried_waits_again_keeps_all_attempts_and_has_no_finish_time()
    {
        var job = JobThatEndedAs(JobStatus.Failed);
        var now = DateTime.UtcNow;

        job.Retry(now);

        job.Status.Should().Be(JobStatus.Waiting);
        job.RunAt.Should().Be(now);
        job.Attempts.Should().HaveCount(ScheduledJob.MaxAttempts);
        job.FinishedAt.Should().BeNull();
    }

    [Theory]
    [InlineData(JobStatus.Waiting)]
    [InlineData(JobStatus.Succeeded)]
    [InlineData(JobStatus.Cancelled)]
    public void Job_that_has_not_failed_cannot_be_retried(JobStatus status)
    {
        var job = JobThatEndedAs(status);

        var retrying = () => job.Retry(DateTime.UtcNow);

        retrying.Should().Throw<DomainException>();
    }

    [Fact]
    public void Retried_job_that_fails_again_fails_for_good_at_once_with_the_fifth_error_in_its_history()
    {
        var job = JobThatEndedAs(JobStatus.Failed);
        job.Retry(DateTime.UtcNow);

        job.Fail("fifth", DateTime.UtcNow);

        job.Status.Should().Be(JobStatus.Failed);
        job.Attempts.Should().HaveCount(5);
        job.Attempts[^1].Error.Should().Be("fifth");
    }

    private static ScheduledJob WaitingJob()
    {
        return new ScheduledJob(new JobKey("team-lock", Guid.NewGuid().ToString()), DateTime.UtcNow);
    }

    private static ScheduledJob FailedThreeTimes()
    {
        var job = WaitingJob();
        job.Fail("first", DateTime.UtcNow);
        job.Fail("second", DateTime.UtcNow);
        job.Fail("third", DateTime.UtcNow);
        return job;
    }

    private static ScheduledJob JobThatEndedAs(JobStatus status)
    {
        var job = status == JobStatus.Failed ? FailedThreeTimes() : WaitingJob();
        switch (status)
        {
            case JobStatus.Succeeded:
                job.Succeed(DateTime.UtcNow);
                break;
            case JobStatus.Failed:
                job.Fail("fourth", DateTime.UtcNow);
                break;
            case JobStatus.Cancelled:
                job.Cancel();
                break;
        }
        return job;
    }
}
