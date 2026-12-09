using Identity.Contracts;
using Identity.Core;
using Identity.Core.Connections;
using Identity.Core.Following;
using Identity.Core.PositionSimulation;
using Identity.Core.Profile;
using Identity.Core.UserPositions;
using Identity.Core.Users;
using Identity.Infrastructure.Connections;
using Identity.Infrastructure.UserPositions;
using Identity.Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo4j.Driver;
using Shared.Infrastructure;

namespace Identity.Infrastructure;

public static class IdentityModuleExtensions
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<IdentityModuleDbContext>(configuration, "identity");
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.AddScoped<JwtTokenFactory>();
        services.AddHostedService<IdentityModuleInitializer>();

        services.AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<IdentityModuleDbContext>();

        // One driver for the whole application; it opens connections to Neo4j only when a session needs one.
        var neo4j = configuration.GetSection("Neo4j");
        services.AddSingleton(_ => GraphDatabase.Driver(neo4j["Uri"]!, AuthTokens.Basic(neo4j["User"]!, neo4j["Password"]!)));
        services.AddScoped<FollowGraph>();

        services.AddScoped<IConnectionRepository, ConnectionRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<IdentityModuleDbContext>());
        services.AddScoped<IConnectionReadRepository, ConnectionReadRepository>();

        services.AddScoped<FollowingService>();
        services.AddScoped<FollowingQueries>();

        services.AddScoped<IUserPositionRepository, UserPositionRepository>();
        services.AddScoped<IUserPositionReadRepository, UserPositionReadRepository>();

        services.AddScoped<PositionSimulationService>();
        services.AddScoped<PositionSimulationQueries>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserReadRepository, UserReadRepository>();

        services.AddScoped<ProfileService>();
        services.AddScoped<ProfileQueries>();

        services.AddScoped<IIdentityApi, IdentityApi>();

        return services;
    }
}
