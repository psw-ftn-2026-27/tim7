using System.Net;
using System.Net.Http.Json;
using Exploration.Application.NarrationAuthoring;
using Exploration.Domain.Narrations;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.NarrationAuthoring;

public class NarrationAuthoringCommandTests : BaseIntegrationTest
{
    public NarrationAuthoringCommandTests(ExplorationApiFactory factory) : base(factory) { }

    private static readonly VoiceSettingsDto Guy = new("en-US-GuyNeural", NarrationSpeed.Fast);

    [Fact]
    public async Task Generating_audio_stores_a_current_recording_for_every_key_point_of_the_tour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tour = TourSeed.DraftHarbourWalkWithNarration;

        var response = await client.PostAsync($"/api/exploration/tours/{tour.Id}/narration/generate", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var generation = await response.Content.ReadFromJsonAsync<AudioGenerationDto>(JsonOptions);
        generation!.IsCompleted.Should().BeTrue();
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.TourNarrations.Single(narration => narration.TourId == tour.Id);
        tour.KeyPoints.Select(keyPoint => stored.StateOf(keyPoint.Id, keyPoint.Description))
            .Should().AllBeEquivalentTo(RecordingState.Current);
    }

    [Fact]
    public async Task When_the_service_refuses_a_call_midway_the_recordings_generated_before_it_stay_saved_and_current()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tour = TourSeed.DraftCanalWalkWithNarrationWhoseSecondKeyPointTheServiceRefuses;
        var keyPoints = tour.KeyPoints;

        var response = await client.PostAsync($"/api/exploration/tours/{tour.Id}/narration/generate", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var generation = await response.Content.ReadFromJsonAsync<AudioGenerationDto>(JsonOptions);
        generation!.IsCompleted.Should().BeFalse();
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.TourNarrations.Single(narration => narration.TourId == tour.Id);
        stored.StateOf(keyPoints[0].Id, keyPoints[0].Description).Should().Be(RecordingState.Current);
        stored.StateOf(keyPoints[1].Id, keyPoints[1].Description).Should().Be(RecordingState.Missing);
        stored.StateOf(keyPoints[2].Id, keyPoints[2].Description).Should().Be(RecordingState.Missing);
    }

    [Fact]
    public async Task Anonymous_user_cannot_enable_a_narration()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/exploration/tours/{TourSeed.FortressWalk.Id}/narration", Guy);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_enable_a_narration()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync($"/api/exploration/tours/{TourSeed.FortressWalk.Id}/narration", Guy);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_the_voice_of_a_narration()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/exploration/tours/{TourSeed.DraftHarbourWalkWithNarration.Id}/narration/voice", Guy);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_change_the_voice_of_a_narration()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync($"/api/exploration/tours/{TourSeed.DraftHarbourWalkWithNarration.Id}/narration/voice", Guy);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_generate_audio()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/exploration/tours/{TourSeed.DraftHarbourWalkWithNarration.Id}/narration/generate", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_generate_audio()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/exploration/tours/{TourSeed.DraftHarbourWalkWithNarration.Id}/narration/generate", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_disable_a_narration()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/exploration/tours/{TourSeed.DraftHarbourWalkWithNarration.Id}/narration");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_disable_a_narration()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/exploration/tours/{TourSeed.DraftHarbourWalkWithNarration.Id}/narration");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
