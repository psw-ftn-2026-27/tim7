namespace Shared.Infrastructure.Jobs;

// Declared here and implemented in a module's Infrastructure, so the runner can call a module's code
// for its kind of job without the shared code depending on any module. Registered as scoped.
public interface IJobHandler
{
    // The same kind the module passes to JobScheduler.ScheduleAsync.
    string Kind { get; }

    Task HandleAsync(string subjectId);
}
