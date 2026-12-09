using FluentAssertions;
using Identity.Infrastructure;
using Identity.Infrastructure.Connections;
using Identity.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Identity.Tests.Integration;

// The transfer has no endpoint: it runs when the application starts, so the test starts the module's initializer.
public class FollowGraphTransferTests : BaseIntegrationTest
{
    public FollowGraphTransferTests(IdentityApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Follows_that_existed_only_in_the_relational_database_are_in_the_graph_after_startup()
    {
        Factory.ResetFollowGraph([]);
        var initializer = Factory.Services.GetServices<IHostedService>().OfType<IdentityModuleInitializer>().Single();

        await initializer.StartAsync(CancellationToken.None);

        using var scope = Factory.Services.CreateScope();
        var followGraph = scope.ServiceProvider.GetRequiredService<FollowGraph>();
        var followers = await followGraph.GetFollowersAsync(UserSeed.Explorer.Id);
        followers.Should().Contain(follower => follower.UserId == UserSeed.SecondExplorer.Id);
        followers.Should().Contain(follower => follower.UserId == UserSeed.ProfiledExplorer.Id);
        followers.Should().NotContain(follower => follower.UserId == UserSeed.RequestingExplorer.Id);
        var followed = await followGraph.GetFollowingAsync(UserSeed.Explorer.Id);
        followed.Should().Contain(user => user.UserId == UserSeed.FollowedExplorer.Id);
        followed.Should().NotContain(user => user.UserId == UserSeed.AwaitedExplorer.Id);
    }
}
