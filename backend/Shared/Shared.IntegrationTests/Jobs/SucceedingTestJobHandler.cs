using Shared.Infrastructure.Jobs;

namespace Shared.IntegrationTests.Jobs;

internal sealed class SucceedingTestJobHandler : IJobHandler
{
    public const string JobKind = "test-succeeding";

    public string Kind => JobKind;

    public Task HandleAsync(string subjectId)
    {
        return Task.CompletedTask;
    }
}
