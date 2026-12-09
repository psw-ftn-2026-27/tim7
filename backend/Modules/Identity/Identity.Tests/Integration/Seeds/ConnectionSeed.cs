using Identity.Core.Connections;

namespace Identity.Tests.Integration.Seeds;

internal static class ConnectionSeed
{
    private static readonly DateTime SeededAt = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    public static readonly Connection SecondExplorerFollowsExplorer;
    public static readonly Connection ExplorerFollowsFollowedExplorer;
    public static readonly Connection ExplorerAwaitsAwaitedExplorer;
    public static readonly Connection RequestingExplorerAwaitsExplorer;
    public static readonly Connection ProfiledExplorerFollowsExplorer;
    public static readonly Connection ExplorerAndMutualExplorerFollowEachOther;

    static ConnectionSeed()
    {
        SecondExplorerFollowsExplorer = new(UserSeed.SecondExplorer.Id, UserSeed.Explorer.Id);
        SecondExplorerFollowsExplorer.SendRequest(UserSeed.SecondExplorer.Id, SeededAt);
        SecondExplorerFollowsExplorer.Accept(UserSeed.Explorer.Id, SeededAt);

        ExplorerFollowsFollowedExplorer = new(UserSeed.Explorer.Id, UserSeed.FollowedExplorer.Id);
        ExplorerFollowsFollowedExplorer.SendRequest(UserSeed.Explorer.Id, SeededAt);
        ExplorerFollowsFollowedExplorer.Accept(UserSeed.FollowedExplorer.Id, SeededAt);

        ExplorerAwaitsAwaitedExplorer = new(UserSeed.Explorer.Id, UserSeed.AwaitedExplorer.Id);
        ExplorerAwaitsAwaitedExplorer.SendRequest(UserSeed.Explorer.Id, SeededAt);

        RequestingExplorerAwaitsExplorer = new(UserSeed.RequestingExplorer.Id, UserSeed.Explorer.Id);
        RequestingExplorerAwaitsExplorer.SendRequest(UserSeed.RequestingExplorer.Id, SeededAt);

        ProfiledExplorerFollowsExplorer = new(UserSeed.ProfiledExplorer.Id, UserSeed.Explorer.Id);
        ProfiledExplorerFollowsExplorer.SendRequest(UserSeed.ProfiledExplorer.Id, SeededAt);
        ProfiledExplorerFollowsExplorer.Accept(UserSeed.Explorer.Id, SeededAt);

        ExplorerAndMutualExplorerFollowEachOther = new(UserSeed.Explorer.Id, UserSeed.MutualExplorer.Id);
        ExplorerAndMutualExplorerFollowEachOther.SendRequest(UserSeed.Explorer.Id, SeededAt);
        ExplorerAndMutualExplorerFollowEachOther.Accept(UserSeed.MutualExplorer.Id, SeededAt);
        ExplorerAndMutualExplorerFollowEachOther.SendRequest(UserSeed.MutualExplorer.Id, SeededAt);
    }

    public static Connection[] All =>
    [
        SecondExplorerFollowsExplorer, ExplorerFollowsFollowedExplorer, ExplorerAwaitsAwaitedExplorer, RequestingExplorerAwaitsExplorer,
        ProfiledExplorerFollowsExplorer, ExplorerAndMutualExplorerFollowEachOther
    ];
}
