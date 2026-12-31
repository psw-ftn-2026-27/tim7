using System.Net;
using System.Net.Http.Json;
using Exploration.Application.PostcardAnalytics;
using Exploration.Domain.Tours;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.PostcardAnalytics;

public class PostcardAnalyticsQueryTests : BaseIntegrationTest
{
    public PostcardAnalyticsQueryTests(ExplorationApiFactory factory) : base(factory) { }

    // The seeds are made when the tests start, so a day on each side of today surely covers them.
    private static string StatisticsAddress(Tour tour)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return $"/api/exploration/tours/{tour.Id}/postcard-statistics?from={today.AddDays(-1):yyyy-MM-dd}&to={today.AddDays(1):yyyy-MM-dd}";
    }

    [Fact]
    public async Task Author_sees_the_postcard_statistics_of_their_tour()
    {
        var tour = TourSeed.PublishedVineyards;
        var client = Factory.CreateClientFor(tour.AuthorId, "explorer");
        var postcards = PostcardSeed.All.Where(postcard => postcard.TourId == tour.Id).ToList();
        var opened = PostcardSeed.FifthExplorersOpenedPostcardFromTheCellarInTheVineyards;
        var executionCount = TourExecutionSeed.All.Count(execution => execution.TourId == tour.Id && execution.PostcardId is not null);

        var statistics = await client.GetFromJsonAsync<PostcardStatisticsDto>(StatisticsAddress(tour), JsonOptions);

        statistics!.PostcardCount.Should().Be(postcards.Count);
        statistics.OpenedShare.Should().Be(100m * postcards.Count(postcard => postcard.OpenedAt is not null) / postcards.Count);
        statistics.AverageTimeToOpeningInSeconds.Should().BeApproximately((opened.OpenedAt!.Value - opened.CreatedAt).TotalSeconds, 0.001);
        statistics.StartedExecutionCount.Should().Be(executionCount);
        statistics.TopKeyPoints.Select(keyPoint => keyPoint.KeyPointName).Should().BeEquivalentTo(postcards.Select(postcard => postcard.KeyPointName));
        statistics.WeeklyPostcards.Sum(weekly => weekly.PostcardCount).Should().Be(postcards.Count);
    }

    [Fact]
    public async Task Statistics_of_another_authors_tour_are_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync(StatisticsAddress(TourSeed.PublishedVineyards));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_postcard_statistics()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(StatisticsAddress(TourSeed.PublishedVineyards));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_postcard_statistics()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(StatisticsAddress(TourSeed.PublishedVineyards));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
