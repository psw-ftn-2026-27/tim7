using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.Emails;
using Shared.Infrastructure.Jobs;
using Shared.IntegrationTests.Jobs;
using Shared.IntegrationTests.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.IntegrationTests;

// Unlike a module's factory it is not empty: the shared code has no module of its own,
// so the test project registers the job handlers the runner calls.
public sealed class SharedApiFactory : ExplorerApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(services =>
        {
            services.AddScoped<IJobHandler, SucceedingTestJobHandler>();
            services.AddScoped<IJobHandler, FailingTestJobHandler>();
        });
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<SharedApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly SharedApiFactory Factory;

    protected BaseIntegrationTest(SharedApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<JobsDbContext>(SharedSeed.All);
        Factory.Reseed<EmailsDbContext>([]);
    }
}
