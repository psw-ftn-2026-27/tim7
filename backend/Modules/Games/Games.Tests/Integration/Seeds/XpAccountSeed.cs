using Games.Domain.Xp;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class XpAccountSeed
{
    public static readonly XpAccount SecondExplorerWithPathfinderTitle;

    static XpAccountSeed()
    {
        SecondExplorerWithPathfinderTitle = new XpAccount(WellKnownUsers.SecondExplorer);
        SecondExplorerWithPathfinderTitle.EarnXp(XpSource.Quiz, 60, new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc));
        SecondExplorerWithPathfinderTitle.EarnXp(XpSource.LocationChallenge, 50, new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc));
    }

    public static XpAccount[] All => [SecondExplorerWithPathfinderTitle];
}
