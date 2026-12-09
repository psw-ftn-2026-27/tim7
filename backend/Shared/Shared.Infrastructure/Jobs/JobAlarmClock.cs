using Hangfire;

namespace Shared.Infrastructure.Jobs;

// The only place that asks Hangfire to wake a one-off job, so the library stays out of everything a module calls.
internal sealed class JobAlarmClock
{
    private readonly IBackgroundJobClient _hangfire;

    public JobAlarmClock(IBackgroundJobClient hangfire)
    {
        _hangfire = hangfire;
    }

    // Hangfire keeps the wake-up time in whole seconds, so the time is rounded up;
    // a wake-up even a fraction of a second early would find the job not yet due and do nothing.
    public void WakeAt(Guid jobId, DateTime runAt)
    {
        var wholeSeconds = runAt.AddTicks(-(runAt.Ticks % TimeSpan.TicksPerSecond));
        var wakeAt = wholeSeconds < runAt ? wholeSeconds.AddSeconds(1) : wholeSeconds;

        _hangfire.Schedule<JobRunner>(runner => runner.RunAsync(jobId), new DateTimeOffset(wakeAt, TimeSpan.Zero));
    }
}
