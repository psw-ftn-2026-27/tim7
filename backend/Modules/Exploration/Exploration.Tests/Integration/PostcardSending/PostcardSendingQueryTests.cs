using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Exploration.Application.PostcardSending;
using Exploration.Application.Tours;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.PostcardSending;

public class PostcardSendingQueryTests : BaseIntegrationTest
{
    public PostcardSendingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Draft_for_a_completed_key_point_carries_its_data_and_the_beginning_of_its_story()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SixthExplorer, "explorer");
        var tour = TourSeed.PublishedOldTownWalk;
        var keyPoint = tour.KeyPoints[0];

        var draft = await client.GetFromJsonAsync<PostcardDraftDto>($"/api/exploration/postcards/tours/{tour.Id}/key-points/{keyPoint.Id}/draft", JsonOptions);

        draft.Should().Be(new PostcardDraftDto(
            keyPoint.Name,
            keyPoint.Image,
            new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude),
            keyPoint.Description,
            keyPoint.Description));
    }

    // The exact list of fields guards that no secret, whole story or tourist is ever added to the answer.
    [Fact]
    public async Task Anyone_with_the_link_opens_a_postcard_without_the_secret_the_whole_story_or_the_tourist()
    {
        var client = Factory.CreateClient();
        var seeded = PostcardSeed.FifthExplorersPostcardFromTheVineyardsWithAMessage;

        var body = await client.GetFromJsonAsync<JsonElement>($"/api/exploration/postcards/{seeded.Id}", JsonOptions);

        body.EnumerateObject().Select(field => field.Name).Should()
            .BeEquivalentTo("keyPointName", "image", "location", "excerpt", "message", "tourId");
        body.GetProperty("excerpt").GetString().Should().Be(seeded.Excerpt.Text);
        body.GetProperty("message").GetString().Should().Be(seeded.Message);
    }

    [Fact]
    public async Task Postcard_of_a_published_tour_leads_to_the_tour()
    {
        var client = Factory.CreateClient();
        var seeded = PostcardSeed.FifthExplorersPostcardFromTheVineyardsWithAMessage;

        var postcard = await client.GetFromJsonAsync<PostcardDto>($"/api/exploration/postcards/{seeded.Id}", JsonOptions);

        postcard!.TourId.Should().Be(seeded.TourId);
    }

    [Fact]
    public async Task Postcard_of_an_archived_tour_still_opens_with_the_data_it_was_made_with_but_does_not_lead_to_the_tour()
    {
        var client = Factory.CreateClient();
        var seeded = PostcardSeed.ThirdExplorersPostcardFromTheArchivedLakesideWithOlderData;

        var postcard = await client.GetFromJsonAsync<PostcardDto>($"/api/exploration/postcards/{seeded.Id}", JsonOptions);

        postcard.Should().Be(new PostcardDto(
            seeded.KeyPointName,
            seeded.Image,
            new LocationDto(seeded.Location.Latitude, seeded.Location.Longitude),
            seeded.Excerpt.Text,
            seeded.Message,
            null));
    }

    [Fact]
    public async Task Postcard_that_does_not_exist_is_not_found()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/postcards/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Tourist_sees_only_their_own_postcards_with_the_opened_ones_marked()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.FifthExplorer, "explorer");
        var expected = PostcardSeed.All
            .Where(postcard => postcard.TouristId == TourExecutionSeed.FifthExplorer)
            .Select(postcard => new MyPostcardDto(postcard.Id, postcard.KeyPointName, postcard.Image, postcard.OpenedAt is not null));

        var postcards = await client.GetFromJsonAsync<List<MyPostcardDto>>("/api/exploration/postcards/mine", JsonOptions);

        postcards.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_their_postcards()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/exploration/postcards/mine");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_their_postcards()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/exploration/postcards/mine");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
