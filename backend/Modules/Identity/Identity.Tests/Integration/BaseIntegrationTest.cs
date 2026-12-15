using System.Text.Json;
using System.Text.Json.Serialization;
using Identity.Core.Connections;
using Identity.Infrastructure;
using Identity.Infrastructure.Connections;
using Identity.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
using Neo4j.Driver;
using Shared.Tests;
using Xunit;

namespace Identity.Tests.Integration;

public sealed class IdentityApiFactory : ExplorerApiFactory
{
    /// <summary>
    /// Restores the follow graph to the seeded baseline: wipes it and writes the given accepted
    /// requests. Tests share the development Neo4j, whose graph may be wiped at any time, so this
    /// is the graph's counterpart of <see cref="ExplorerApiFactory.Reseed{TContext}"/>.
    /// </summary>
    internal void ResetFollowGraph(List<FollowRequest> acceptedRequests)
    {
        // The driver offers only asynchronous calls; Task.Run keeps the wait off xUnit's synchronization context.
        Task.Run(() => ResetFollowGraphAsync(acceptedRequests)).GetAwaiter().GetResult();
    }

    private async Task ResetFollowGraphAsync(List<FollowRequest> acceptedRequests)
    {
        await using (var session = Services.GetRequiredService<IDriver>().AsyncSession())
        {
            var cursor = await session.RunAsync("MATCH (node) DETACH DELETE node");
            await cursor.ConsumeAsync();
        }

        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<FollowGraph>().AddFollowsAsync(acceptedRequests);
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<IdentityApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly IdentityApiFactory Factory;

    protected BaseIntegrationTest(IdentityApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<IdentityModuleDbContext>(IdentitySeed.All);
        Factory.ResetFollowGraph(IdentitySeed.AcceptedRequests);
    }
}
