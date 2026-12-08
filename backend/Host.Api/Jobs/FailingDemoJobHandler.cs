using Shared.Infrastructure.Jobs;

namespace Host.Api.Jobs;

// Development only: a one-off job that always fails, to show the four attempts in the log.
internal sealed class FailingDemoJobHandler : IJobHandler
{
    public const string JobKind = "platform-demo-failing";

    public string Kind => JobKind;

    public Task HandleAsync(string subjectId)
    {
        throw new InvalidOperationException($"Demo job {subjectId} failed on purpose.");
    }
}
