using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Infrastructure.Jobs;

public static class BackgroundJobsExtensions
{
    // Called by Host.Api after every AddXxxModule, so the modules' tables are migrated before any job runs.
    public static IServiceCollection AddBackgroundJobs(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<JobsDbContext>(configuration, "jobs");
        services.AddHostedService<JobsInitializer>();

        // Hangfire is only the alarm clock and keeps its own tables in its own schema.
        // Its automatic retry is off: ScheduledJob.Fail decides about retries.
        services.AddHangfire(hangfire => hangfire
            .UsePostgreSqlStorage(
                options => options.UseNpgsqlConnection(configuration.GetConnectionString("Database")!),
                new PostgreSqlStorageOptions { SchemaName = "hangfire" })
            .UseFilter(new AutomaticRetryAttribute { Attempts = 0 }));

        services.AddScoped<JobAlarmClock>();
        // The constructor is internal because its dependencies are, so the container gets a factory.
        services.AddScoped(provider => new JobScheduler(
            provider.GetRequiredService<JobsDbContext>(), provider.GetRequiredService<JobAlarmClock>()));
        // The administrator's overview of the jobs, for the controller in Host.Api.
        services.AddScoped(provider => new JobOverviewQueries(provider.GetRequiredService<JobsDbContext>()));
        services.AddScoped(provider => new JobAdministrationService(
            provider.GetRequiredService<JobsDbContext>(), provider.GetRequiredService<JobAlarmClock>()));
        services.AddScoped<JobRunner>();
        services.AddScoped<RecurringJobRunner>();

        // Integration tests switch the server off: jobs are then scheduled but never woken.
        if (ReadRunServer(configuration))
        {
            services.AddHostedService<RecurringJobsRegistration>();
            // One worker: jobs never run at the same time, and due jobs run in the order of their time.
            services.AddHangfireServer(options => options.WorkerCount = 1);
        }

        return services;
    }

    // Called from a module's AddXxxModule. The kind names the periodic job; the schedule is a cron expression in UTC.
    public static IServiceCollection AddRecurringJob<THandler>(
        this IServiceCollection services, string kind, string cronSchedule)
        where THandler : class, IRecurringJobHandler
    {
        services.AddScoped<THandler>();
        return services.AddSingleton(new RecurringJobDefinition(kind, cronSchedule, typeof(THandler)));
    }

    // A missing value means the server runs; a value that is present but invalid stops the server at startup.
    private static bool ReadRunServer(IConfiguration configuration)
    {
        var value = configuration["BackgroundJobs:RunServer"];
        if (value is null)
        {
            return true;
        }

        if (!bool.TryParse(value, out var runServer))
        {
            throw new InvalidOperationException("Configuration value 'BackgroundJobs:RunServer' must be 'true' or 'false'.");
        }

        return runServer;
    }
}
