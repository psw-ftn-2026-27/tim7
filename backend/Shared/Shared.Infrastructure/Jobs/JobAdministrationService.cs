using Microsoft.EntityFrameworkCore;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Jobs;

// The administrator's commands on the one-off jobs.
public sealed class JobAdministrationService
{
    private readonly JobsDbContext _context;
    private readonly JobAlarmClock _alarmClock;

    internal JobAdministrationService(JobsDbContext context, JobAlarmClock alarmClock)
    {
        _context = context;
        _alarmClock = alarmClock;
    }

    // The job is woken at once after the save, so the retry runs in the background as soon as possible.
    public async Task RetryAsync(Guid jobId)
    {
        var job = await _context.ScheduledJobs.SingleOrDefaultAsync(stored => stored.Id == jobId);
        if (job is null)
        {
            throw new NotFoundException($"Job {jobId} does not exist.");
        }

        var waitingJobWithSameKey = await _context.ScheduledJobs.SingleOrDefaultAsync(stored =>
            stored.Key.Kind == job.Key.Kind && stored.Key.SubjectId == job.Key.SubjectId && stored.Status == JobStatus.Waiting);

        ManualJobRetry.Retry(job, waitingJobWithSameKey, DateTime.UtcNow);
        await _context.SaveChangesAsync();

        _alarmClock.WakeAt(job.Id, job.RunAt);
    }
}
