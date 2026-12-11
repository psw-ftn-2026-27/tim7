using Identity.Core.Connections;

namespace Identity.Tests.Integration.Seeds;

internal static class IdentitySeed
{
    public static object[] All => [.. RoleSeed.All, .. UserSeed.All, .. ConnectionSeed.All, .. UserPositionSeed.All];

    // The seeded follows, which the follow graph holds before every test.
    public static List<FollowRequest> AcceptedRequests =>
        ConnectionSeed.All
            .SelectMany(connection => connection.Requests)
            .Where(request => request.Status == FollowRequestStatus.Accepted)
            .ToList();
}
