using System.Net;
using System.Net.Http.Json;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.PostcardSending;

public class PostcardSendingCommandTests : BaseIntegrationTest
{
    public PostcardSendingCommandTests(ExplorationApiFactory factory) : base(factory) { }

    private static string PostcardsAddress(Guid tourId, Guid keyPointId)
    {
        return $"/api/exploration/postcards/tours/{tourId}/key-points/{keyPointId}";
    }

    // The tourist entered nothing, so the fields travel empty and there is no photo.
    private static MultipartFormDataContent CreateEmptyForm()
    {
        return new MultipartFormDataContent
        {
            { new StringContent(""), "Excerpt" },
            { new StringContent(""), "Message" }
        };
    }

    [Fact]
    public async Task Tourist_makes_a_postcard_from_a_completed_key_point_without_entering_anything_and_it_is_recorded()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SixthExplorer, "explorer");
        var tour = TourSeed.PublishedOldTownWalk;
        var keyPoint = tour.KeyPoints[0];
        using var form = CreateEmptyForm();
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var postcardCountBefore = arrangeContext.Postcards.Count();

        var response = await client.PostAsync(PostcardsAddress(tour.Id, keyPoint.Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var postcardId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Postcards.Count().Should().Be(postcardCountBefore + 1);
        var stored = assertContext.Postcards.Single(postcard => postcard.Id == postcardId);
        stored.TouristId.Should().Be(TourExecutionSeed.SixthExplorer);
        stored.TourId.Should().Be(tour.Id);
        stored.KeyPointId.Should().Be(keyPoint.Id);
        stored.KeyPointName.Should().Be(keyPoint.Name);
        stored.Location.Should().Be(keyPoint.Location);
        stored.Image.Should().Be(keyPoint.Image);
        stored.Excerpt.Text.Should().Be(keyPoint.Description);
        stored.Message.Should().BeNull();
        stored.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task A_postcard_from_a_key_point_the_tourist_has_not_completed_is_rejected_and_nothing_is_recorded()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SixthExplorer, "explorer");
        var tour = TourSeed.PublishedOldTownWalk;
        using var form = CreateEmptyForm();
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var postcardCountBefore = arrangeContext.Postcards.Count();

        var response = await client.PostAsync(PostcardsAddress(tour.Id, tour.KeyPoints[1].Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Postcards.Count().Should().Be(postcardCountBefore);
    }

    [Fact]
    public async Task A_postcard_from_a_key_point_that_does_not_exist_is_rejected_and_nothing_is_recorded()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SixthExplorer, "explorer");
        using var form = CreateEmptyForm();
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var postcardCountBefore = arrangeContext.Postcards.Count();

        var response = await client.PostAsync(PostcardsAddress(TourSeed.PublishedOldTownWalk.Id, Guid.NewGuid()), form);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Postcards.Count().Should().Be(postcardCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_make_a_postcard()
    {
        var client = Factory.CreateClient();
        var tour = TourSeed.PublishedOldTownWalk;
        using var form = CreateEmptyForm();

        var response = await client.PostAsync(PostcardsAddress(tour.Id, tour.KeyPoints[0].Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_make_a_postcard()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var tour = TourSeed.PublishedOldTownWalk;
        using var form = CreateEmptyForm();

        var response = await client.PostAsync(PostcardsAddress(tour.Id, tour.KeyPoints[0].Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Opening_a_postcard_without_sign_in_is_recorded()
    {
        var client = Factory.CreateClient();
        var seeded = PostcardSeed.FifthExplorersPostcardFromTheVineyardsWithAMessage;

        var response = await client.PostAsync($"/api/exploration/postcards/{seeded.Id}/open", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Postcards.Single(postcard => postcard.Id == seeded.Id);
        stored.OpenedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Opening_by_the_signed_in_tourist_who_made_the_postcard_is_not_recorded()
    {
        var seeded = PostcardSeed.FifthExplorersPostcardFromTheVineyardsWithAMessage;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var response = await client.PostAsync($"/api/exploration/postcards/{seeded.Id}/open", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Postcards.Single(postcard => postcard.Id == seeded.Id);
        stored.OpenedAt.Should().BeNull();
    }

    [Fact]
    public async Task Opening_a_postcard_that_does_not_exist_is_not_found_and_records_nothing()
    {
        var client = Factory.CreateClient();
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var openedCountBefore = arrangeContext.Postcards.Count(postcard => postcard.OpenedAt != null);

        var response = await client.PostAsync($"/api/exploration/postcards/{Guid.NewGuid()}/open", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Postcards.Count(postcard => postcard.OpenedAt != null).Should().Be(openedCountBefore);
    }
}
