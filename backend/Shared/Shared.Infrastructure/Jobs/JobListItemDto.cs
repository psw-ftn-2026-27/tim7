namespace Shared.Infrastructure.Jobs;

// At is when a waiting job runs, and when a succeeded or failed job finished.
public sealed record JobListItemDto(Guid Id, string Kind, string SubjectId, DateTime At, int AttemptCount);
