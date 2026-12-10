using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Social.Domain.ClubOutings;
using Social.Domain.Clubs;
using Xunit;

namespace Social.Tests.Unit.ClubOutings;

public class ClubOutingOrganizerTests
{
    private static readonly DateTime ScheduledAt = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Departure = new(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime BeforeDeparture = new(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime AfterDeparture = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    // Explorer owns the club, SecondExplorer is a moderator and Administrator a regular member.
    private static Club CreateClubWithModeratorAndMember()
    {
        var club = new Club(WellKnownUsers.Explorer, "Planinari Fruške gore", "Vikend ture po stazama Fruške gore.", ["https://example.com/fruska-gora.jpg"]);
        club.RequestToJoin(WellKnownUsers.SecondExplorer);
        club.AcceptRequest(WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer);
        club.PromoteToModerator(WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer);
        club.RequestToJoin(WellKnownUsers.Administrator);
        club.AcceptRequest(WellKnownUsers.Explorer, WellKnownUsers.Administrator);
        return club;
    }

    private static ClubOuting ScheduleBy(Club club, Guid organizerId, DateTime departure)
    {
        return club.ScheduleOuting(organizerId, Guid.NewGuid(), true, departure, ScheduledAt);
    }

    [Fact]
    public void Outing_cannot_be_cancelled_after_its_departure()
    {
        var club = CreateClubWithModeratorAndMember();
        var outing = ScheduleBy(club, WellKnownUsers.Explorer, Departure);

        var cancelling = () => ClubOutingOrganizer.Cancel(club, outing, WellKnownUsers.Explorer, AfterDeparture);

        cancelling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelled_outing_cannot_be_cancelled_again()
    {
        var club = CreateClubWithModeratorAndMember();
        var outing = ScheduleBy(club, WellKnownUsers.Explorer, Departure);
        ClubOutingOrganizer.Cancel(club, outing, WellKnownUsers.Explorer, BeforeDeparture);

        var cancelling = () => ClubOutingOrganizer.Cancel(club, outing, WellKnownUsers.Explorer, BeforeDeparture);

        cancelling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Moderator_cancels_an_outing_that_the_owner_scheduled()
    {
        var club = CreateClubWithModeratorAndMember();
        var outing = ScheduleBy(club, WellKnownUsers.Explorer, Departure);

        ClubOutingOrganizer.Cancel(club, outing, WellKnownUsers.SecondExplorer, BeforeDeparture);

        outing.Status.Should().Be(ClubOutingStatus.Cancelled);
    }

    [Fact]
    public void Regular_member_cannot_cancel_an_outing()
    {
        var club = CreateClubWithModeratorAndMember();
        var outing = ScheduleBy(club, WellKnownUsers.Explorer, Departure);

        var cancelling = () => ClubOutingOrganizer.Cancel(club, outing, WellKnownUsers.Administrator, BeforeDeparture);

        cancelling.Should().Throw<DomainException>();
        outing.Status.Should().Be(ClubOutingStatus.Scheduled);
    }

    [Fact]
    public void Closing_the_club_cancels_only_its_future_outings_and_leaves_past_and_cancelled_ones_as_they_are()
    {
        var club = CreateClubWithModeratorAndMember();
        var pastOuting = ScheduleBy(club, WellKnownUsers.Explorer, new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc));
        var cancelledOuting = ScheduleBy(club, WellKnownUsers.Explorer, Departure);
        ClubOutingOrganizer.Cancel(club, cancelledOuting, WellKnownUsers.Explorer, ScheduledAt);
        var futureOuting = ScheduleBy(club, WellKnownUsers.SecondExplorer, Departure);

        ClubOutingOrganizer.CloseClub(club, [pastOuting, cancelledOuting, futureOuting], WellKnownUsers.Explorer, BeforeDeparture);

        club.Status.Should().Be(ClubStatus.Closed);
        new[] { pastOuting.Status, cancelledOuting.Status, futureOuting.Status }
            .Should().Equal(ClubOutingStatus.Scheduled, ClubOutingStatus.Cancelled, ClubOutingStatus.Cancelled);
    }
}
