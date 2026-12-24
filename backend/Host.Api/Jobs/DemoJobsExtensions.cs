using System.Reflection;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Shared.Infrastructure.Jobs;

namespace Host.Api.Jobs;

// Program.cs calls both only in development, so the demo does not exist anywhere else.
internal static class DemoJobsExtensions
{
    public static IServiceCollection AddDemoJobs(this IServiceCollection services)
    {
        services.AddScoped<IJobHandler, DemoJobHandler>();
        services.AddScoped<IJobHandler, FailingDemoJobHandler>();
        return services.AddRecurringJob<DemoRecurringJob>(DemoRecurringJob.JobKind, DemoRecurringJob.CronSchedule);
    }

    public static IMvcBuilder AddDemoJobsController(this IMvcBuilder mvc)
    {
        return mvc.ConfigureApplicationPartManager(manager =>
            manager.FeatureProviders.Add(new DemoJobsControllerProvider()));
    }

    // MVC finds only public controllers by itself; this adds the internal demo controller to the list.
    private sealed class DemoJobsControllerProvider : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
        {
            feature.Controllers.Add(typeof(DemoJobsController).GetTypeInfo());
        }
    }
}
