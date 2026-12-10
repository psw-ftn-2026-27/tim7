using System.Net;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.NarrationAuthoring;

public class NarrationAuthoringQueryTests : BaseIntegrationTest
{
    public NarrationAuthoringQueryTests(ExplorationApiFactory factory) : base(factory) { }

    private const string GuyFast = "voice=en-US-GuyNeural&speed=Fast";

    [Fact]
    public async Task Author_hears_a_preview_of_the_chosen_voice()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tour = TourSeed.FortressWalk;

        var response = await client.GetAsync($"/api/exploration/tours/{tour.Id}/narration/voice/preview?{GuyFast}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("audio/mpeg");
        (await response.Content.ReadAsByteArrayAsync()).Should().NotBeEmpty();
    }

    [Fact]
    public async Task Anonymous_user_cannot_preview_a_voice()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tours/{TourSeed.FortressWalk.Id}/narration/voice/preview?{GuyFast}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_preview_a_voice()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/tours/{TourSeed.FortressWalk.Id}/narration/voice/preview?{GuyFast}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
