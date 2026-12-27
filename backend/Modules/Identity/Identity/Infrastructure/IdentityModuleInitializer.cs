using Identity.Core;
using Identity.Core.Connections;
using Identity.Infrastructure.Connections;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Identity.Infrastructure;

internal sealed class IdentityModuleInitializer : IHostedService
{
    private const string AdministratorRole = "administrator";

    internal static readonly string[] Roles = [AdministratorRole, "explorer"];

    private const string DemoPassword = "Password1!";

    private static readonly (Guid Id, string Email, string Role, string FirstName, string LastName, DateOnly BirthDate, string City)[] DemoUsers =
    [
        (Guid.Parse("10000000-0000-0000-0000-000000000001"), "admin1@explorer.dev", "administrator", "Ana", "Petrović", new DateOnly(1985, 3, 14), "Novi Sad"),
        (Guid.Parse("10000000-0000-0000-0000-000000000002"), "admin2@explorer.dev", "administrator", "Marko", "Jovanović", new DateOnly(1990, 7, 2), "Beograd"),
        (Guid.Parse("20000000-0000-0000-0000-000000000001"), "explorer1@explorer.dev", "explorer", "Jelena", "Nikolić", new DateOnly(1998, 11, 23), "Novi Sad"),
        (Guid.Parse("20000000-0000-0000-0000-000000000002"), "explorer2@explorer.dev", "explorer", "Stefan", "Ilić", new DateOnly(2001, 5, 9), "Niš"),
        (Guid.Parse("20000000-0000-0000-0000-000000000003"), "explorer3@explorer.dev", "explorer", "Milica", "Đorđević", new DateOnly(1995, 1, 30), "Kragujevac")
    ];

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;
    private readonly IConfiguration _configuration;

    public IdentityModuleInitializer(IServiceProvider serviceProvider, IHostEnvironment environment,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _environment = environment;
        _configuration = configuration;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityModuleDbContext>();
        await dbContext.Database.MigrateAsync();

        // The graph is only a copy of the accepted requests. In development it is emptied at every start,
        // so follows that tests left in the shared Neo4j are replaced by those in PostgreSQL.
        var followGraph = scope.ServiceProvider.GetRequiredService<FollowGraph>();
        if (_configuration.GetValue<bool>("Neo4j:RebuildOnStartup"))
        {
            await followGraph.RemoveAllFollowsAsync();
        }

        // Transfer (P5): while the graph holds no follow, the accepted requests are copied from PostgreSQL.
        if (!await followGraph.HasFollowsAsync())
        {
            var acceptedRequests = await dbContext.Set<FollowRequest>()
                .AsNoTracking()
                .Where(request => request.Status == FollowRequestStatus.Accepted)
                .ToListAsync();
            await followGraph.AddFollowsAsync(acceptedRequests);
        }

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole<Guid>(role)), $"role {role}");
            }
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        if (_configuration.GetValue<bool>("DemoContent:Enabled") && !await dbContext.Users.AnyAsync())
        {
            await CreateDemoUsersAsync(userManager);
        }

        if (!_environment.IsDevelopment())
        {
            await CreateMissingAdministratorAsync(userManager);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task CreateDemoUsersAsync(UserManager<ApplicationUser> userManager)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        foreach (var (id, email, role, firstName, lastName, birthDate, city) in DemoUsers)
        {
            // The demo password is public, so outside development nobody may sign in with it: demo administrators
            // do not exist there, and demo explorers have no password and are only authors of the demo content.
            if (!_environment.IsDevelopment() && role == AdministratorRole)
            {
                continue;
            }

            var user = new ApplicationUser(email, firstName, lastName, new BirthDate(birthDate, today), new City(city)) { Id = id };
            var result = _environment.IsDevelopment()
                ? await userManager.CreateAsync(user, DemoPassword)
                : await userManager.CreateAsync(user);
            EnsureSucceeded(result, $"demo account {email}");
            EnsureSucceeded(await userManager.AddToRoleAsync(user, role), $"role of demo account {email}");
        }
    }

    // Checks for an administrator, not for an empty table: users may register before the first administrator exists.
    private async Task CreateMissingAdministratorAsync(UserManager<ApplicationUser> userManager)
    {
        var administrators = await userManager.GetUsersInRoleAsync(AdministratorRole);
        if (administrators.Count > 0)
        {
            return;
        }

        string[] requiredSettings = ["Administrator:Email", "Administrator:Password"];
        var missingSettings = requiredSettings.Where(key => string.IsNullOrWhiteSpace(_configuration[key])).ToList();
        if (missingSettings.Count > 0)
        {
            throw new InvalidOperationException(
                $"No administrator exists and these configuration values are missing: {string.Join(", ", missingSettings)}.");
        }

        // The demo password is in the repository, so with it anyone could sign in as the administrator.
        if (_configuration["Administrator:Password"] == DemoPassword)
        {
            throw new InvalidOperationException("Administrator:Password must not be the public demo password.");
        }

        var email = _configuration["Administrator:Email"]!;
        var administrator = new ApplicationUser { UserName = email, Email = email };
        EnsureSucceeded(await userManager.CreateAsync(administrator, _configuration["Administrator:Password"]!), "administrator");
        EnsureSucceeded(await userManager.AddToRoleAsync(administrator, AdministratorRole), "role of the administrator");
    }

    // Identity reports a failure as a result instead of throwing; its descriptions never contain the password.
    private static void EnsureSucceeded(IdentityResult result, string subject)
    {
        if (!result.Succeeded)
        {
            var reasons = string.Join(" ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Creating the {subject} failed: {reasons}");
        }
    }
}
