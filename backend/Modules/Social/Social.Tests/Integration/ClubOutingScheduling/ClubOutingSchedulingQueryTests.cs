using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Social.Application.ClubOutingScheduling;
using Social.Application.ClubOutings;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ClubOutingScheduling;

public class ClubOutingSchedulingQueryTests : BaseIntegrationTest
{
    public ClubOutingSchedulingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Member_sees_future_outings_of_their_club_nearest_first_and_then_past_ones()
    {
        var client = Factory.CreateClientFor(DemoUsers.Explorer1, "explorer");

        var outings = await client.GetFromJsonAsync<PageResult<ClubOutingDto>>(
            $"/api/social/clubs/{ClubSeed.WalkersWithDemoMember.Id}/outings?page=1&pageSize=10", JsonOptions);

        outings!.Items.Select(outing => outing.Id).Should().Equal(
            ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id,
            ClubOutingSeed.WalkersCancelledOuting.Id,
            ClubOutingSeed.WalkersPastOuting.Id);
    }

    [Fact]
    public async Task Member_sees_how_many_are_registered_for_each_outing_and_whether_they_are_registered()
    {
        var client = Factory.CreateClientFor(DemoUsers.Explorer1, "explorer");

        var outings = await client.GetFromJsonAsync<PageResult<ClubOutingDto>>(
            $"/api/social/clubs/{ClubSeed.WalkersWithDemoMember.Id}/outings?page=1&pageSize=10", JsonOptions);

        var expected = ClubOutingSeed.All
            .Where(outing => outing.ClubId == ClubSeed.WalkersWithDemoMember.Id)
            .Select(outing => new
            {
                outing.Id,
                RegistrationCount = outing.Registrations.Count,
                IsRegistered = outing.Registrations.Any(registration => registration.UserId == DemoUsers.Explorer1)
            });
        outings!.Items.Select(outing => new { outing.Id, outing.RegistrationCount, outing.IsRegistered })
            .Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task User_who_is_not_a_member_does_not_see_the_outings_of_the_club()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/social/clubs/{ClubSeed.WalkersWithDemoMember.Id}/outings");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Search_returns_published_tours_whose_name_contains_the_text()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var tours = await client.GetFromJsonAsync<PageResult<PublishedTourDto>>(
            "/api/social/clubs/outings/tours?name=tvrđav", JsonOptions);

        tours!.Items.Should().NotBeEmpty()
            .And.OnlyContain(tour => tour.Name.Contains("tvrđav", StringComparison.OrdinalIgnoreCase));
    }
}
