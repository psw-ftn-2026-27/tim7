using Shared.Infrastructure.Jobs;

namespace Shared.IntegrationTests.Jobs;

internal sealed class FailingTestJobHandler : IJobHandler
{
    public const string JobKind = "test-failing";

    public string Kind => JobKind;

    public Task HandleAsync(string subjectId)
    {
        throw new InvalidOperationException("The test job fails on purpose.");
    }
}
