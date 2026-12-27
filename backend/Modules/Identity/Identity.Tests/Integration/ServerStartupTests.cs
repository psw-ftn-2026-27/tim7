using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Identity.Core.DTOs;
using Identity.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Identity.Tests.Integration;

// The accounts are made when the application starts, so every test starts it as the server does, on an empty database.
public sealed class ServerStartupTests : BaseIntegrationTest
{
    private const string AdministratorEmail = "server.admin@test.com";
    private const string AdministratorPassword = "ServerSecret1!";

    public ServerStartupTests(IdentityApiFactory factory) : base(factory)
    {
        Factory.Reseed<IdentityModuleDbContext>([]);
    }

    [Fact]
    public async Task Administrator_logs_in_with_the_email_and_password_from_the_server_settings()
    {
        using var server = CreateServer(AdministratorEmail, AdministratorPassword);
        var client = server.CreateClient();
        var request = new LoginDto(AdministratorEmail, AdministratorPassword);

        var response = await client.PostAsJsonAsync("/api/identity/login", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        var administratorRole = assertContext.Roles.Single(role => role.Name == "administrator");
        var administrator = assertContext.Users.Single(user => user.Email == AdministratorEmail);
        assertContext.UserRoles.Should().ContainSingle(userRole => userRole.RoleId == administratorRole.Id)
            .Which.UserId.Should().Be(administrator.Id);
    }

    [Fact]
    public async Task Demo_explorer_on_the_server_cannot_log_in_with_the_demo_password()
    {
        using var server = CreateServer(AdministratorEmail, AdministratorPassword);
        var client = server.CreateClient();
        var request = new LoginDto("explorer1@explorer.dev", "Password1!");

        var response = await client.PostAsJsonAsync("/api/identity/login", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        // Without this the test would also pass if the demo explorer were never created.
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        assertContext.Users.Should().Contain(user => user.Email == "explorer1@explorer.dev");
    }

    [Fact]
    public void Application_does_not_start_without_an_administrator_and_the_settings_for_one()
    {
        using var server = CreateServer("", "");

        var start = () => server.CreateClient();

        start.Should().Throw<InvalidOperationException>();
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        var administratorRole = assertContext.Roles.Single(role => role.Name == "administrator");
        assertContext.UserRoles.Should().NotContain(userRole => userRole.RoleId == administratorRole.Id);
    }

    [Fact]
    public void Application_does_not_start_when_the_administrator_would_get_the_public_demo_password()
    {
        using var server = CreateServer(AdministratorEmail, "Password1!");

        var start = () => server.CreateClient();

        start.Should().Throw<InvalidOperationException>();
        using var assertContext = Factory.CreateContext<IdentityModuleDbContext>();
        assertContext.Users.Should().NotContain(user => user.Email == AdministratorEmail);
    }

    // A second application over the same test database: WithWebHostBuilder adds settings to the existing
    // factory, so its constructor, which recreates the database, does not run again.
    private WebApplicationFactory<Program> CreateServer(string administratorEmail, string administratorPassword)
    {
        var development = Factory.Services.GetRequiredService<IConfiguration>();
        return Factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("DemoContent:Enabled", "true");
            builder.UseSetting("Administrator:Email", administratorEmail);
            builder.UseSetting("Administrator:Password", administratorPassword);

            // These are blank outside development, and the application cannot run without them.
            builder.UseSetting("Jwt:Key", development["Jwt:Key"]);
            builder.UseSetting("Neo4j:Uri", development["Neo4j:Uri"]);
            builder.UseSetting("Neo4j:User", development["Neo4j:User"]);
            builder.UseSetting("Neo4j:Password", development["Neo4j:Password"]);
        });
    }
}
