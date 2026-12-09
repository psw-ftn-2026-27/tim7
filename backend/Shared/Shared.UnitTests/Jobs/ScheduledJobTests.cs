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
        job.Succeed();

        var succeedingAgain = () => job.Succeed();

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
                job.Succeed();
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
