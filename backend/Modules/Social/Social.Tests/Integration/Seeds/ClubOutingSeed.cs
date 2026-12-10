using Shared.Tests;
using Social.Domain.ClubOutings;

namespace Social.Tests.Integration.Seeds;

// Tours are referenced by IDs unknown to Exploration, so their names show as unknown.
internal static class ClubOutingSeed
{
    public static readonly ClubOuting WalkersUpcomingOuting;
    public static readonly ClubOuting WalkersPastOuting;
    public static readonly ClubOuting WalkersCancelledOuting;

    static ClubOutingSeed()
    {
        var walkers = ClubSeed.WalkersWithDemoMember;
        WalkersUpcomingOuting = walkers.ScheduleOuting(WellKnownUsers.Explorer, Guid.NewGuid(), true, DateTime.UtcNow.AddMonths(1), DateTime.UtcNow);
        WalkersPastOuting = walkers.ScheduleOuting(WellKnownUsers.Explorer, Guid.NewGuid(), true, new DateTime(2026, 1, 10, 18, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc));
        WalkersCancelledOuting = walkers.ScheduleOuting(WellKnownUsers.Explorer, Guid.NewGuid(), true, DateTime.UtcNow.AddMonths(2), DateTime.UtcNow);
        ClubOutingOrganizer.Cancel(walkers, WalkersCancelledOuting, WellKnownUsers.Explorer, DateTime.UtcNow);
    }

    public static ClubOuting[] All => [WalkersUpcomingOuting, WalkersPastOuting, WalkersCancelledOuting];
}
