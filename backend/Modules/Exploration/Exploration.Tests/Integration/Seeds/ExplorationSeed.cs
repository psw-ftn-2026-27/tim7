namespace Exploration.Tests.Integration.Seeds;

internal static class ExplorationSeed
{
    public static object[] All => [.. TourSeed.All, .. TourPreferenceSeed.All, .. TourExecutionSeed.All, .. ReviewSeed.All, .. ChatSeed.All, .. NarrationSeed.All, .. LocationSearchSeed.All];
}
