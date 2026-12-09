using Microsoft.EntityFrameworkCore;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Jobs;

// What a module calls, through its own port, to schedule, move and cancel a one-off job. Times are UTC.
public sealed class JobScheduler
{
    private readonly JobsDbContext _context;
    private readonly JobAlarmClock _alarmClock;

    internal JobScheduler(JobsDbContext context, JobAlarmClock alarmClock)
    {
        _context = context;
        _alarmClock = alarmClock;
    }

    // Scheduling a key that already waits moves that job instead of making a second one.
    public async Task ScheduleAsync(string kind, string subjectId, DateTime runAt)
    {
        var key = new JobKey(kind, subjectId);
        var job = await FindWaitingAsync(key);
        if (job is null)
        {
            job = new ScheduledJob(key, runAt);
            _context.ScheduledJobs.Add(job);
        }
        else
        {
            job.Reschedule(runAt);
        }

        await _context.SaveChangesAsync();
        _alarmClock.WakeAt(job.Id, job.RunAt);
    }

    // Cancelling a key with no waiting job is not an error. The wake-up stays with Hangfire and finds the job cancelled.
    public async Task CancelAsync(string kind, string subjectId)
    {
        var job = await FindWaitingAsync(new JobKey(kind, subjectId));
        if (job is null)
        {
            return;
        }

        job.Cancel();
        await _context.SaveChangesAsync();
    }

    private Task<ScheduledJob?> FindWaitingAsync(JobKey key)
    {
        return _context.ScheduledJobs.SingleOrDefaultAsync(job =>
            job.Key.Kind == key.Kind && job.Key.SubjectId == key.SubjectId && job.Status == JobStatus.Waiting);
    }
}
