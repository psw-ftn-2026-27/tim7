using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Shared.Infrastructure.Jobs;

// Called only by Hangfire on a periodic job's schedule. A run that throws is only logged: no record, no retry.
internal sealed class RecurringJobRunner
{
    private readonly IEnumerable<RecurringJobDefinition> _definitions;
    private readonly IServiceProvider _services;
    private readonly ILogger<RecurringJobRunner> _logger;

    public RecurringJobRunner(
        IEnumerable<RecurringJobDefinition> definitions, IServiceProvider services, ILogger<RecurringJobRunner> logger)
    {
        _definitions = definitions;
        _services = services;
        _logger = logger;
    }

    public async Task RunAsync(string kind)
    {
        try
        {
            var definition = _definitions.SingleOrDefault(declared => declared.Kind == kind);
            if (definition is null)
            {
                _logger.LogWarning("Recurring job {Kind}: no longer declared, run skipped.", kind);
                return;
            }

            var handler = (IRecurringJobHandler)_services.GetRequiredService(definition.HandlerType);
            await handler.RunAsync();
            _logger.LogInformation("Recurring job {Kind}: succeeded.", kind);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Recurring job {Kind}: failed and will run again on its schedule.", kind);
        }
    }
}
