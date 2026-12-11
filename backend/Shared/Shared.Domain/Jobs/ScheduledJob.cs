using Shared.Domain.Exceptions;

namespace Shared.Domain.Jobs;

// A one-off job a module scheduled. The wake-up library only remembers when to wake the job;
// the truth about the job (key, status, failed attempts) lives here. All times are UTC.
public sealed class ScheduledJob : AggregateRoot
{
    public const int MaxAttempts = 4;
    public static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(30);

    private readonly List<JobAttempt> _attempts = [];

    public JobKey Key { get; private set; }
    public DateTime RunAt { get; private set; }
    public JobStatus Status { get; private set; }
    // When the job succeeded or failed for good; empty while it waits and for a cancelled job.
    public DateTime? FinishedAt { get; private set; }
    public IReadOnlyList<JobAttempt> Attempts => _attempts;

    private ScheduledJob()
    {
        Key = null!;
    }

    public ScheduledJob(JobKey key, DateTime runAt)
        : base(Guid.NewGuid())
    {
        EnsureUtc(runAt);
        Key = key;
        RunAt = runAt;
        Status = JobStatus.Waiting;
    }

    // A wake-up that comes for a job that is no longer waiting, or that was moved later, finds nothing to do.
    public bool IsDueAt(DateTime now)
    {
        return Status == JobStatus.Waiting && RunAt <= now;
    }

    public void Reschedule(DateTime runAt)
    {
        EnsureWaiting();
        EnsureUtc(runAt);
        RunAt = runAt;
    }

    public void Cancel()
    {
        EnsureWaiting();
        Status = JobStatus.Cancelled;
    }

    public void Succeed(DateTime at)
    {
        EnsureWaiting();
        Status = JobStatus.Succeeded;
        FinishedAt = at;
    }

    public void Fail(string error, DateTime at)
    {
        EnsureWaiting();
        _attempts.Add(new JobAttempt(at, error));

        if (_attempts.Count < MaxAttempts)
        {
            RunAt = at + RetryDelay;
            return;
        }

        Status = JobStatus.Failed;
        FinishedAt = at;
    }

    // An administrator's manual retry of a job that failed for good. The job keeps its attempts,
    // so Fail makes it failed again on the next failure: a manual retry gives exactly one attempt.
    public void Retry(DateTime now)
    {
        if (Status != JobStatus.Failed)
        {
            throw new DomainException("Only a failed job can be retried.");
        }
        EnsureUtc(now);

        Status = JobStatus.Waiting;
        RunAt = now;
        FinishedAt = null;
    }

    // A time without a zone would be read differently on every server, so only UTC is accepted.
    private static void EnsureUtc(DateTime runAt)
    {
        if (runAt.Kind != DateTimeKind.Utc)
        {
            throw new DomainException("The job time must be in UTC.");
        }
    }

    private void EnsureWaiting()
    {
        if (Status != JobStatus.Waiting)
        {
            throw new DomainException("The job is no longer waiting.");
        }
    }
}
