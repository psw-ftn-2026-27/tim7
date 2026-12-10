using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.ClubOutingRegistration;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ClubOutingRegistration;

public class ClubOutingRegistrationQueryTests : BaseIntegrationTest
{
    public ClubOutingRegistrationQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Member_sees_the_outing_with_its_registered_members_and_their_e_mails()
    {
        var client = Factory.CreateClientFor(DemoUsers.Explorer1, "explorer");
        var seeded = ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered;

        var outing = await client.GetFromJsonAsync<ClubOutingDetailsDto>(
            $"/api/social/clubs/outings/{seeded.Id}", JsonOptions);

        outing!.Id.Should().Be(seeded.Id);
        outing.RegistrationCount.Should().Be(seeded.Registrations.Count);
        outing.IsRegistered.Should().BeTrue();
        outing.Registrants.Select(registrant => registrant.UserId)
            .Should().BeEquivalentTo(seeded.Registrations.Select(registration => registration.UserId));
        outing.Registrants.Should().OnlyContain(registrant => !string.IsNullOrEmpty(registrant.Email));
    }

    [Fact]
    public async Task User_who_is_not_a_member_does_not_see_the_outing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync(
            $"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
