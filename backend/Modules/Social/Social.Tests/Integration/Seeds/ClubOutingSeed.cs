using Shared.Tests;
using Social.Domain.ClubOutings;

namespace Social.Tests.Integration.Seeds;

// Tours are referenced by IDs unknown to Exploration, so their names show as unknown and nobody has them;
// the demo member's registration is seeded as if the tour were free.
internal static class ClubOutingSeed
{
    public static readonly ClubOuting WalkersUpcomingOutingWithDemoMemberRegistered;
    public static readonly ClubOuting WalkersPastOuting;
    public static readonly ClubOuting WalkersCancelledOuting;

    static ClubOutingSeed()
    {
        var walkers = ClubSeed.WalkersWithDemoMember;
        WalkersUpcomingOutingWithDemoMemberRegistered = walkers.ScheduleOuting(WellKnownUsers.Explorer, Guid.NewGuid(), true, DateTime.UtcNow.AddMonths(1), DateTime.UtcNow);
        ClubOutingOrganizer.Register(walkers, WalkersUpcomingOutingWithDemoMemberRegistered, DemoUsers.Explorer1, true, false, DateTime.UtcNow);
        WalkersPastOuting = walkers.ScheduleOuting(WellKnownUsers.Explorer, Guid.NewGuid(), true, new DateTime(2026, 1, 10, 18, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc));
        WalkersCancelledOuting = walkers.ScheduleOuting(WellKnownUsers.Explorer, Guid.NewGuid(), true, DateTime.UtcNow.AddMonths(2), DateTime.UtcNow);
        ClubOutingOrganizer.Cancel(walkers, WalkersCancelledOuting, WellKnownUsers.Explorer, DateTime.UtcNow);
    }

    public static ClubOuting[] All => [WalkersUpcomingOutingWithDemoMemberRegistered, WalkersPastOuting, WalkersCancelledOuting];
}
