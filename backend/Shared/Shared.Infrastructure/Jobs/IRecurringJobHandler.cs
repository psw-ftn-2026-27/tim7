namespace Shared.Infrastructure.Jobs;

// Implemented in a module's Infrastructure and declared with AddRecurringJob in its AddXxxModule.
public interface IRecurringJobHandler
{
    Task RunAsync();
}
