namespace Shared.IntegrationTests.Seeds;

internal static class SharedSeed
{
    public static object[] All => [.. ScheduledJobSeed.All];
}
