namespace Shared.Infrastructure.Jobs;

// One periodic job a module declared with AddRecurringJob: its kind, its cron schedule and the handler that runs it.
internal sealed record RecurringJobDefinition(string Kind, string CronSchedule, Type HandlerType);
