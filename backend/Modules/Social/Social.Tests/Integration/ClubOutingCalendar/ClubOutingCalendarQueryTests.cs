using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.ClubOutings;
using Social.Domain.ClubOutings;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ClubOutingCalendar;

public class ClubOutingCalendarQueryTests : BaseIntegrationTest
{
    public ClubOutingCalendarQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Member_sees_only_the_outings_of_the_chosen_month_with_registrations_and_whether_they_are_registered()
    {
        var departure = ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.DepartureAt;
        var from = new DateTime(departure.Year, departure.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddMonths(1);
        var client = Factory.CreateClientFor(DemoUsers.Explorer1, "explorer");

        var outings = await client.GetFromJsonAsync<List<ClubOutingDto>>(
            $"/api/social/clubs/{ClubSeed.WalkersWithDemoMember.Id}/outings/calendar?from={from:O}&to={to:O}", JsonOptions);

        var expected = ClubOutingSeed.All
            .Where(outing => outing.ClubId == ClubSeed.WalkersWithDemoMember.Id
                && outing.DepartureAt >= from && outing.DepartureAt < to)
            .Select(outing => new
            {
                outing.Id,
                RegistrationCount = outing.Registrations.Count,
                IsRegistered = outing.Registrations.Any(registration => registration.UserId == DemoUsers.Explorer1)
            });
        outings!.Select(outing => new { outing.Id, outing.RegistrationCount, outing.IsRegistered })
            .Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Cancelled_outing_of_the_chosen_month_is_shown_as_cancelled()
    {
        var departure = ClubOutingSeed.WalkersCancelledOuting.DepartureAt;
        var from = new DateTime(departure.Year, departure.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddMonths(1);
        var client = Factory.CreateClientFor(DemoUsers.Explorer1, "explorer");

        var outings = await client.GetFromJsonAsync<List<ClubOutingDto>>(
            $"/api/social/clubs/{ClubSeed.WalkersWithDemoMember.Id}/outings/calendar?from={from:O}&to={to:O}", JsonOptions);

        outings.Should().ContainSingle(outing => outing.Id == ClubOutingSeed.WalkersCancelledOuting.Id)
            .Which.Status.Should().Be(ClubOutingStatus.Cancelled);
    }

    [Fact]
    public async Task Range_longer_than_a_month_is_cut_to_a_month_from_its_start()
    {
        var from = ClubOutingSeed.WalkersPastOuting.DepartureAt.AddDays(-1);
        var to = ClubOutingSeed.WalkersCancelledOuting.DepartureAt.AddDays(1);
        var client = Factory.CreateClientFor(DemoUsers.Explorer1, "explorer");

        var outings = await client.GetFromJsonAsync<List<ClubOutingDto>>(
            $"/api/social/clubs/{ClubSeed.WalkersWithDemoMember.Id}/outings/calendar?from={from:O}&to={to:O}", JsonOptions);

        outings!.Select(outing => outing.Id).Should().Equal(ClubOutingSeed.WalkersPastOuting.Id);
    }

    [Fact]
    public async Task User_who_is_not_a_member_does_not_see_the_calendar_of_the_club()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync(
            $"/api/social/clubs/{ClubSeed.WalkersWithDemoMember.Id}/outings/calendar?from=2026-12-01T00:00:00Z&to=2027-01-01T00:00:00Z");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Anonymous_user_does_not_see_the_calendar_of_a_club()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(
            $"/api/social/clubs/{ClubSeed.WalkersWithDemoMember.Id}/outings/calendar?from=2026-12-01T00:00:00Z&to=2027-01-01T00:00:00Z");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
