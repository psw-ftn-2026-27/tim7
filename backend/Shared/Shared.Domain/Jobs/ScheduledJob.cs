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

    public void Succeed()
    {
        EnsureWaiting();
        Status = JobStatus.Succeeded;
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
