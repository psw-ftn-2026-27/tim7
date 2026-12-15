using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Social.Domain.ClubOutings;
using Social.Domain.Clubs;
using Xunit;

namespace Social.Tests.Unit.ClubOutings;

public class ClubOutingTests
{
    private static readonly DateTime ScheduledAt = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Departure = new(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime BeforeDeparture = new(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime AfterDeparture = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    // Explorer owns the club and SecondExplorer is a regular member.
    private static Club CreateClubWithMember()
    {
        var club = new Club(WellKnownUsers.Explorer, "Planinari Fruške gore", "Vikend ture po stazama Fruške gore.", ["https://example.com/fruska-gora.jpg"]);
        club.RequestToJoin(WellKnownUsers.SecondExplorer);
        club.AcceptRequest(WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer);
        return club;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Registered_member_cannot_unregister_after_the_departure_or_from_a_cancelled_outing(bool isCancelled)
    {
        var club = CreateClubWithMember();
        var outing = club.ScheduleOuting(WellKnownUsers.Explorer, Guid.NewGuid(), true, Departure, ScheduledAt);
        ClubOutingOrganizer.Register(club, outing, WellKnownUsers.SecondExplorer, true, false, ScheduledAt);
        if (isCancelled)
        {
            ClubOutingOrganizer.Cancel(club, outing, WellKnownUsers.Explorer, ScheduledAt);
        }

        var unregistering = () => outing.Unregister(WellKnownUsers.SecondExplorer, isCancelled ? BeforeDeparture : AfterDeparture);

        unregistering.Should().Throw<DomainException>();
        outing.Registrations.Should().ContainSingle(registration => registration.UserId == WellKnownUsers.SecondExplorer);
    }

    [Fact]
    public void Member_who_is_not_registered_cannot_unregister()
    {
        var club = CreateClubWithMember();
        var outing = club.ScheduleOuting(WellKnownUsers.Explorer, Guid.NewGuid(), true, Departure, ScheduledAt);
        ClubOutingOrganizer.Register(club, outing, WellKnownUsers.Explorer, true, false, ScheduledAt);

        var unregistering = () => outing.Unregister(WellKnownUsers.SecondExplorer, BeforeDeparture);

        unregistering.Should().Throw<DomainException>();
        outing.Registrations.Should().ContainSingle(registration => registration.UserId == WellKnownUsers.Explorer);
    }
}
