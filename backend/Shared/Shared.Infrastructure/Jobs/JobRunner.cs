using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Jobs;

// Called only by Hangfire when a job's wake-up comes. Runs the module's handler for the job's kind
// and records the outcome on the job; retries are decided by ScheduledJob.Fail, not by Hangfire.
internal sealed class JobRunner
{
    private readonly JobsDbContext _context;
    private readonly IServiceProvider _services;
    private readonly JobAlarmClock _alarmClock;
    private readonly ILogger<JobRunner> _logger;

    public JobRunner(JobsDbContext context, IServiceProvider services, JobAlarmClock alarmClock, ILogger<JobRunner> logger)
    {
        _context = context;
        _services = services;
        _alarmClock = alarmClock;
        _logger = logger;
    }

    public async Task RunAsync(Guid jobId)
    {
        try
        {
            await RunJobAsync(jobId);
        }
        catch (Exception exception)
        {
            // Reached only when the jobs table itself cannot be read or written; a handler's error is a failed attempt above.
            // Nothing escapes to Hangfire, which would otherwise keep its own record of a failure we already log.
            _logger.LogError(exception, "Job {JobId} could not be run.", jobId);
        }
    }

    private async Task RunJobAsync(Guid jobId)
    {
        var now = DateTime.UtcNow;
        var job = await _context.ScheduledJobs.SingleOrDefaultAsync(scheduled => scheduled.Id == jobId);
        if (job is null || !job.IsDueAt(now))
        {
            return;
        }

        var attempt = job.Attempts.Count + 1;
        var error = await HandleAsync(job.Key);
        if (error is null)
        {
            job.Succeed(DateTime.UtcNow);
            await _context.SaveChangesAsync();
            _logger.LogInformation(
                "Job {Kind}/{SubjectId}, attempt {Attempt}: succeeded.", job.Key.Kind, job.Key.SubjectId, attempt);
            return;
        }

        job.Fail(error, now);
        await _context.SaveChangesAsync();
        if (job.Status == JobStatus.Waiting)
        {
            _alarmClock.WakeAt(job.Id, job.RunAt);
            _logger.LogWarning(
                "Job {Kind}/{SubjectId}, attempt {Attempt}: failed and will be retried at {RunAt}. Error: {Error}",
                job.Key.Kind, job.Key.SubjectId, attempt, job.RunAt, error);
            return;
        }

        _logger.LogError(
            "Job {Kind}/{SubjectId}, attempt {Attempt}: failed for good. Error: {Error}",
            job.Key.Kind, job.Key.SubjectId, attempt, error);
    }

    // Returns the error of a failed run, or null when the handler succeeded.
    private async Task<string?> HandleAsync(JobKey key)
    {
        try
        {
            var handler = _services.GetServices<IJobHandler>().SingleOrDefault(registered => registered.Kind == key.Kind);
            if (handler is null)
            {
                return $"No handler is registered for the job kind '{key.Kind}'.";
            }

            await handler.HandleAsync(key.SubjectId);
            return null;
        }
        catch (Exception exception)
        {
            return exception.Message;
        }
    }
}
