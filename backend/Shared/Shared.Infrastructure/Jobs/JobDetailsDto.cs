namespace Shared.Infrastructure.Jobs;

// At has the same meaning as in JobListItemDto; the attempts are the failed runs, oldest first.
public sealed record JobDetailsDto(
    Guid Id, string Kind, string SubjectId, DateTime At, int AttemptCount, List<JobAttemptDto> Attempts);
