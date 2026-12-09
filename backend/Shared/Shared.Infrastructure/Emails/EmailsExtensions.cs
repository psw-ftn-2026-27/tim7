using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.Jobs;

namespace Shared.Infrastructure.Emails;

public static class EmailsExtensions
{
    // Called by Host.Api next to AddBackgroundJobs, whose JobScheduler the sender uses.
    public static IServiceCollection AddEmails(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<EmailsDbContext>(configuration, "emails");
        services.AddHostedService<EmailsInitializer>();

        services.AddScoped<SmtpEmailClient>();
        services.AddScoped<IJobHandler, EmailJobHandler>();
        // The constructor is internal because its dependencies are, so the container gets a factory.
        services.AddScoped(provider => new EmailSender(
            provider.GetRequiredService<EmailsDbContext>(), provider.GetRequiredService<JobScheduler>()));

        return services;
    }
}
