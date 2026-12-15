using System.Net;
using System.Net.Http.Json;
using Exploration.Contracts;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Social.Application.ClubOutingScheduling;
using Social.Domain.ClubOutings;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ClubOutingScheduling;

public class ClubOutingSchedulingCommandTests : BaseIntegrationTest
{
    public ClubOutingSchedulingCommandTests(SocialApiFactory factory) : base(factory) { }

    // Exploration seeds its published demo tours in development, with IDs generated at startup,
    // so the test reads one through the contract, as Social itself does.
    private async Task<Guid> FindPublishedDemoTourIdAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tours = await explorationApi.GetPublishedToursAsync("Petrovaradinskom tvrđavom", 1, 1);
        return tours.Items.Single().TourId;
    }

    [Fact]
    public async Task Owner_schedules_an_outing_and_it_is_written_for_the_club()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tourId = await FindPublishedDemoTourIdAsync();
        var departure = DateTime.UtcNow.AddDays(14);
        var request = new ScheduleOutingDto(tourId, departure);
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var outingCountBefore = arrangeContext.ClubOutings.Count();

        var response = await client.PostAsJsonAsync($"/api/social/clubs/{ClubSeed.FruskaGoraHikers.Id}/outings", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var createdId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ClubOutings.Count().Should().Be(outingCountBefore + 1);
        var stored = assertContext.ClubOutings.Single(outing => outing.Id == createdId);
        stored.ClubId.Should().Be(ClubSeed.FruskaGoraHikers.Id);
        stored.TourId.Should().Be(tourId);
        stored.DepartureAt.Should().BeCloseTo(departure, TimeSpan.FromMilliseconds(1));
        stored.Status.Should().Be(ClubOutingStatus.Scheduled);
    }

    [Fact]
    public async Task Outing_of_a_tour_that_does_not_exist_is_not_found_and_nothing_is_written()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new ScheduleOutingDto(Guid.NewGuid(), DateTime.UtcNow.AddDays(14));
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var outingCountBefore = arrangeContext.ClubOutings.Count();

        var response = await client.PostAsJsonAsync($"/api/social/clubs/{ClubSeed.FruskaGoraHikers.Id}/outings", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ClubOutings.Count().Should().Be(outingCountBefore);
    }

    [Fact]
    public async Task Outing_in_a_closed_club_is_rejected_and_nothing_is_written()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new ScheduleOutingDto(await FindPublishedDemoTourIdAsync(), DateTime.UtcNow.AddDays(14));
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var outingCountBefore = arrangeContext.ClubOutings.Count();

        var response = await client.PostAsJsonAsync($"/api/social/clubs/{ClubSeed.ClosedKayakers.Id}/outings", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.ClubOutings.Count().Should().Be(outingCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_schedule_an_outing()
    {
        var client = Factory.CreateClient();
        var request = new ScheduleOutingDto(Guid.NewGuid(), DateTime.UtcNow.AddDays(14));

        var response = await client.PostAsJsonAsync($"/api/social/clubs/{ClubSeed.FruskaGoraHikers.Id}/outings", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_schedule_an_outing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new ScheduleOutingDto(Guid.NewGuid(), DateTime.UtcNow.AddDays(14));

        var response = await client.PostAsJsonAsync($"/api/social/clubs/{ClubSeed.FruskaGoraHikers.Id}/outings", request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Owner_cancels_an_outing_and_it_is_written_as_cancelled()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.ClubOutings.Single(outing => outing.Id == ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id);
        stored.Status.Should().Be(ClubOutingStatus.Cancelled);
    }

    [Fact]
    public async Task Anonymous_user_cannot_cancel_an_outing()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_cancel_an_outing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/social/clubs/outings/{ClubOutingSeed.WalkersUpcomingOutingWithDemoMemberRegistered.Id}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
