using Shared.Domain.Exceptions;

namespace Shared.Domain.Jobs;

// Decides about an administrator's manual retry. The rule spans two jobs, so it lives here and not in ScheduledJob:
// a key has at most one waiting job, so a failed job whose key got a new waiting job in the meantime is not retried.
public static class ManualJobRetry
{
    public static void Retry(ScheduledJob failedJob, ScheduledJob? waitingJobWithSameKey, DateTime now)
    {
        if (waitingJobWithSameKey is not null)
        {
            throw new DomainException("A job with the same key is already waiting.");
        }

        failedJob.Retry(now);
    }
}
