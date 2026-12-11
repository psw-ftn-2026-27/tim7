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
    internal static readonly string[] Roles = ["administrator", "explorer"];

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
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        if (_environment.IsDevelopment() && !await dbContext.Users.AnyAsync())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            foreach (var (id, email, role, firstName, lastName, birthDate, city) in DemoUsers)
            {
                var user = new ApplicationUser(email, firstName, lastName, new BirthDate(birthDate, today), new City(city)) { Id = id };
                await userManager.CreateAsync(user, DemoPassword);
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
