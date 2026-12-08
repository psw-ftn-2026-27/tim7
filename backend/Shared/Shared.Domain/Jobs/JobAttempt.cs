namespace Shared.Domain.Jobs;

// One failed run of a job: when it happened and what went wrong.
public sealed record JobAttempt
{
    public DateTime At { get; private init; }
    public string Error { get; private init; }

    private JobAttempt()
    {
        Error = null!;
    }

    public JobAttempt(DateTime at, string error)
    {
        At = at;
        Error = error;
    }
}
