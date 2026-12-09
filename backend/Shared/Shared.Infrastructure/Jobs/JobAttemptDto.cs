namespace Shared.Infrastructure.Jobs;

public sealed record JobAttemptDto(DateTime At, string Error);
