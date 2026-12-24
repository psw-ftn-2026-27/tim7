using Shared.Infrastructure.Jobs;

namespace Host.Api.Jobs;

// Development only: a one-off job that always succeeds and only writes a line to the log.
internal sealed class DemoJobHandler : IJobHandler
{
    public const string JobKind = "platform-demo";

    private readonly ILogger<DemoJobHandler> _logger;

    public DemoJobHandler(ILogger<DemoJobHandler> logger)
    {
        _logger = logger;
    }

    public string Kind => JobKind;

    public Task HandleAsync(string subjectId)
    {
        _logger.LogInformation("Demo job {SubjectId} ran", subjectId);
        return Task.CompletedTask;
    }
}
