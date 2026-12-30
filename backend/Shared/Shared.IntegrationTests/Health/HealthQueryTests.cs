using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Host.Api.Health;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Shared.IntegrationTests.Health;

public class HealthQueryTests : BaseIntegrationTest
{
    public HealthQueryTests(SharedApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Application_is_healthy_and_names_its_version_when_both_databases_answer()
    {
        const string version = "0123456789abcdef0123456789abcdef01234567";
        using var server = Factory.WithWebHostBuilder(builder => builder.UseSetting("Application:Version", version));
        var client = server.CreateClient();

        var response = await client.GetAsync("/api/platform/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var health = await response.Content.ReadFromJsonAsync<HealthDto>(JsonOptions);
        health.Should().Be(new HealthDto(version, true));
    }

    // Nothing listens on port 1, so the connection to that database is refused.
    [Theory]
    [InlineData("ConnectionStrings:Database", "Host=localhost;Port=1;Database=explorer;Username=postgres;Password=admin")]
    [InlineData("Neo4j:Uri", "bolt://localhost:1")]
    public async Task Application_without_one_database_is_not_healthy_and_tells_nothing_about_the_reason(
        string setting, string closedAddress)
    {
        using var server = Factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting(setting, closedAddress);
            builder.ConfigureTestServices(RemoveInitializers);
        });
        var client = server.CreateClient();

        var response = await client.GetAsync("/api/platform/health");

        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>(JsonOptions);
        // Nothing but these two may be in the answer: no address, password or error.
        body.Should().ContainKeys("version", "isHealthy").And.HaveCount(2);
        body!["isHealthy"].GetBoolean().Should().BeFalse();
        body["version"].GetString().Should().Be("lokalna");
    }

    // The initializers migrate the databases at startup, so without one the application would not start at all.
    private static void RemoveInitializers(IServiceCollection services)
    {
        var initializers = services
            .Where(service => service.ServiceType == typeof(IHostedService)
                && service.ImplementationType?.Name.EndsWith("Initializer") == true)
            .ToList();
        initializers.ForEach(initializer => services.Remove(initializer));
    }
}
