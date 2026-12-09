using Shared.Infrastructure.Jobs;

namespace Host.Api.Jobs;

// Development only: a periodic job that writes a line to the log every five minutes.
internal sealed class DemoRecurringJob : IRecurringJobHandler
{
    public const string JobKind = "platform-demo-recurring";
    public const string CronSchedule = "*/5 * * * *";

    private readonly ILogger<DemoRecurringJob> _logger;

    public DemoRecurringJob(ILogger<DemoRecurringJob> logger)
    {
        _logger = logger;
    }

    public Task RunAsync()
    {
        _logger.LogInformation("Demo recurring job ran");
        return Task.CompletedTask;
    }
}
