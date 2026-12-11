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
    public static readonly Connection FollowedExplorerFollowsPopularExplorer;
    public static readonly Connection MutualExplorerFollowsPopularExplorer;
    public static readonly Connection MutualExplorerFollowsProfiledExplorer;
    public static readonly Connection MutualExplorerFollowsFollowedExplorer;
    public static readonly Connection FollowedExplorerFollowsAwaitedExplorer;
    public static readonly Connection FollowedExplorerFollowsRejectingExplorer;
    public static readonly Connection RejectingExplorerRejectedExplorer;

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

        FollowedExplorerFollowsPopularExplorer = new(UserSeed.FollowedExplorer.Id, UserSeed.PopularExplorer.Id);
        FollowedExplorerFollowsPopularExplorer.SendRequest(UserSeed.FollowedExplorer.Id, SeededAt);
        FollowedExplorerFollowsPopularExplorer.Accept(UserSeed.PopularExplorer.Id, SeededAt);

        MutualExplorerFollowsPopularExplorer = new(UserSeed.MutualExplorer.Id, UserSeed.PopularExplorer.Id);
        MutualExplorerFollowsPopularExplorer.SendRequest(UserSeed.MutualExplorer.Id, SeededAt);
        MutualExplorerFollowsPopularExplorer.Accept(UserSeed.PopularExplorer.Id, SeededAt);

        MutualExplorerFollowsProfiledExplorer = new(UserSeed.MutualExplorer.Id, UserSeed.ProfiledExplorer.Id);
        MutualExplorerFollowsProfiledExplorer.SendRequest(UserSeed.MutualExplorer.Id, SeededAt);
        MutualExplorerFollowsProfiledExplorer.Accept(UserSeed.ProfiledExplorer.Id, SeededAt);

        MutualExplorerFollowsFollowedExplorer = new(UserSeed.MutualExplorer.Id, UserSeed.FollowedExplorer.Id);
        MutualExplorerFollowsFollowedExplorer.SendRequest(UserSeed.MutualExplorer.Id, SeededAt);
        MutualExplorerFollowsFollowedExplorer.Accept(UserSeed.FollowedExplorer.Id, SeededAt);

        FollowedExplorerFollowsAwaitedExplorer = new(UserSeed.FollowedExplorer.Id, UserSeed.AwaitedExplorer.Id);
        FollowedExplorerFollowsAwaitedExplorer.SendRequest(UserSeed.FollowedExplorer.Id, SeededAt);
        FollowedExplorerFollowsAwaitedExplorer.Accept(UserSeed.AwaitedExplorer.Id, SeededAt);

        FollowedExplorerFollowsRejectingExplorer = new(UserSeed.FollowedExplorer.Id, UserSeed.RejectingExplorer.Id);
        FollowedExplorerFollowsRejectingExplorer.SendRequest(UserSeed.FollowedExplorer.Id, SeededAt);
        FollowedExplorerFollowsRejectingExplorer.Accept(UserSeed.RejectingExplorer.Id, SeededAt);

        RejectingExplorerRejectedExplorer = new(UserSeed.Explorer.Id, UserSeed.RejectingExplorer.Id);
        RejectingExplorerRejectedExplorer.SendRequest(UserSeed.Explorer.Id, SeededAt);
        RejectingExplorerRejectedExplorer.Reject(UserSeed.RejectingExplorer.Id);
    }

    public static Connection[] All =>
    [
        SecondExplorerFollowsExplorer, ExplorerFollowsFollowedExplorer, ExplorerAwaitsAwaitedExplorer, RequestingExplorerAwaitsExplorer,
        ProfiledExplorerFollowsExplorer, ExplorerAndMutualExplorerFollowEachOther, FollowedExplorerFollowsPopularExplorer,
        MutualExplorerFollowsPopularExplorer, MutualExplorerFollowsProfiledExplorer, MutualExplorerFollowsFollowedExplorer,
        FollowedExplorerFollowsAwaitedExplorer, FollowedExplorerFollowsRejectingExplorer, RejectingExplorerRejectedExplorer
    ];
}
