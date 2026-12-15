namespace Shared.Infrastructure.Jobs;

// The three groups of the jobs overview. A cancelled job is in none of them.
public enum JobGroup
{
    Waiting,
    Succeeded,
    Failed
}
