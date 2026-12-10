using System.Net;
using FluentAssertions;
using Shared.Tests;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ClubOutingRegistration;

public class ClubOutingRegistrationCommandTests : BaseIntegrationTest
{
    public ClubOutingRegistrationCommandTests(SocialApiFactory factory) : base(factory) { }

    private static int CountRegistrations(SocialDbContext context)
    {
        return context.ClubOutings.ToList().Sum(outing => outing.Registrations.Count);
    }

    [Fact]
    public async Task Registration_for_an_outing_that_does_not_exist_is_not_found_and_nothing_is_written()
    {
        var client = Factory.CreateClientFor(DemoUsers.Explorer1, "explorer");
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var registrationCountBefore = CountRegistrations(arrangeContext);

        var response = await client.PostAsync($"/api/social/clubs/outings/{Guid.NewGuid()}/register", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        CountRegistrations(assertContext).Should().Be(registrationCountBefore);
    }

    [Fact]
    public async Task Registration_of_a_member_who_has_not_purchased_the_tour_is_rejected_and_nothing_is_written()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var registrationCountBefore = CountRegistrations(arrangeContext);

        var response = await client.PostAsync(
            $"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/register", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        CountRegistrations(assertContext).Should().Be(registrationCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_register_for_an_outing()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/register", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_register_for_an_outing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/register", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Member_unregisters_and_their_registration_is_removed_from_the_outing()
    {
        var client = Factory.CreateClientFor(DemoUsers.Explorer1, "explorer");

        var response = await client.PostAsync(
            $"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/unregister", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.ClubOutings.Single(outing => outing.Id == ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id);
        stored.Registrations.Should().NotContain(registration => registration.UserId == DemoUsers.Explorer1);
    }

    [Fact]
    public async Task Anonymous_user_cannot_unregister_from_an_outing()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/unregister", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_unregister_from_an_outing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/unregister", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
