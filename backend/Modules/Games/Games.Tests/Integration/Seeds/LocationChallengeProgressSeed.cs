using Games.Domain.LocationChallenges;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class LocationChallengeProgressSeed
{
    public static readonly LocationChallengeProgress ExplorerInCityCenterHunt =
        new(WellKnownUsers.Explorer, LocationChallengeSeed.CityCenterHunt.Id);

    public static readonly LocationChallengeProgress SecondExplorerOnePointFromFinishingCityCenterHunt;

    static LocationChallengeProgressSeed()
    {
        var hunt = LocationChallengeSeed.CityCenterHunt;

        SecondExplorerOnePointFromFinishingCityCenterHunt = new LocationChallengeProgress(WellKnownUsers.SecondExplorer, hunt.Id);
        SecondExplorerOnePointFromFinishingCityCenterHunt.Discover(hunt.HiddenPoints[0].Id, hunt.HiddenPoints.Count, hunt.Xp);
    }

    public static LocationChallengeProgress[] All => [ExplorerInCityCenterHunt, SecondExplorerOnePointFromFinishingCityCenterHunt];
}
