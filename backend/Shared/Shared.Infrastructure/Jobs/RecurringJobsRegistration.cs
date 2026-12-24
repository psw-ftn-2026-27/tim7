using Hangfire;
using Hangfire.Storage;
using Microsoft.Extensions.Hosting;

namespace Shared.Infrastructure.Jobs;

// At startup, hands Hangfire the schedule of every periodic job the modules declare
// and removes the ones no module declares any more.
internal sealed class RecurringJobsRegistration : IHostedService
{
    private readonly IEnumerable<RecurringJobDefinition> _definitions;
    private readonly IRecurringJobManager _manager;
    private readonly JobStorage _storage;

    public RecurringJobsRegistration(
        IEnumerable<RecurringJobDefinition> definitions, IRecurringJobManager manager, JobStorage storage)
    {
        _definitions = definitions;
        _manager = manager;
        _storage = storage;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var declared = _definitions.Select(definition => definition.Kind).ToHashSet();

        using (var connection = _storage.GetConnection())
        {
            foreach (var registered in connection.GetRecurringJobs().Where(job => !declared.Contains(job.Id)))
            {
                _manager.RemoveIfExists(registered.Id);
            }
        }

        foreach (var definition in _definitions)
        {
            var kind = definition.Kind;
            _manager.AddOrUpdate<RecurringJobRunner>(
                kind, runner => runner.RunAsync(kind), definition.CronSchedule, new RecurringJobOptions());
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
