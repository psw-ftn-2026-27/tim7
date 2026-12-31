using System.Net;
using System.Net.Http.Json;
using Exploration.Application.LocationSearchAnalytics;
using Exploration.Infrastructure.Persistence;
using Exploration.Infrastructure.Persistence.LocationSearches;
using Microsoft.EntityFrameworkCore;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.LocationSearchAnalytics;

public class LocationSearchAnalyticsQueryTests : BaseIntegrationTest
{
    private const string Area = "south=9.9&west=20.0&north=10.1&east=20.5";

    public LocationSearchAnalyticsQueryTests(ExplorationApiFactory factory) : base(factory) { }

    private static string Period(TimeSpan fromOffset, TimeSpan toOffset)
    {
        var from = DateTime.UtcNow + fromOffset;
        var to = DateTime.UtcNow + toOffset;
        return $"from={from:O}&to={to:O}".Replace("+", "%2B");
    }

    [Fact]
    public async Task Overview_highlights_only_zones_with_enough_queries_and_few_results_counting_each_query_in_the_cell_of_its_center()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var overview = await client.GetFromJsonAsync<QueryZonesOverviewDto>(
            $"/api/exploration/location-searches/zones?{Area}&{Period(TimeSpan.FromDays(-1), TimeSpan.FromDays(1))}", JsonOptions);

        var center = LocationSearchSeed.LowResultZoneQuery01.Center;
        var zone = overview!.Zones.Should().ContainSingle().Which;
        zone.Row.Should().Be(ZoneGrid.RowOf(center.Latitude));
        zone.Column.Should().Be(ZoneGrid.ColumnOf(center.Latitude, center.Longitude));
        zone.QueryCount.Should().Be(LocationSearchSeed.LowResultZone.Length);
        overview.TotalQueryCount.Should().Be(LocationSearchSeed.All.Length);
        overview.TopFilters.Should().Contain(filter => filter.Kind == "Tag" && filter.Value == "river" && filter.QueryCount == 6);
        overview.TopFilters.Should().Contain(filter => filter.Kind == "PriceRange" && filter.Value == "10-50" && filter.QueryCount == 1);
    }

    [Fact]
    public async Task Overview_counts_only_queries_made_in_the_chosen_period()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var overview = await client.GetFromJsonAsync<QueryZonesOverviewDto>(
            $"/api/exploration/location-searches/zones?{Area}&{Period(TimeSpan.FromDays(-10), TimeSpan.FromDays(-2))}", JsonOptions);

        overview!.TotalQueryCount.Should().Be(0);
        overview.Zones.Should().BeEmpty();
    }

    [Fact]
    public async Task Overview_is_not_available_to_an_anonymous_caller()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(
            $"/api/exploration/location-searches/zones?{Area}&{Period(TimeSpan.FromDays(-1), TimeSpan.FromDays(1))}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Overview_is_not_available_to_an_administrator()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(
            $"/api/exploration/location-searches/zones?{Area}&{Period(TimeSpan.FromDays(-1), TimeSpan.FromDays(1))}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Zone_details_show_the_queries_of_the_zone_with_their_tags_difficulties_and_weekly_trend()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var center = LocationSearchSeed.LowResultZoneQuery01.Center;
        var row = ZoneGrid.RowOf(center.Latitude);
        var column = ZoneGrid.ColumnOf(center.Latitude, center.Longitude);

        var details = await client.GetFromJsonAsync<ZoneDetailsDto>(
            $"/api/exploration/location-searches/zones/{row}/{column}?{Period(TimeSpan.FromDays(-15), TimeSpan.FromDays(1))}", JsonOptions);

        details!.QueryCount.Should().Be(LocationSearchSeed.LowResultZone.Length);
        details.TopTags.Should().Contain(tag => tag.Value == "river" && tag.QueryCount == 6);
        details.TopTags.Should().Contain(tag => tag.Value == "castle" && tag.QueryCount == 2);
        details.TopDifficulties.Should().Contain(difficulty => difficulty.Value == "Easy" && difficulty.QueryCount == 4);
        details.Trend.Should().HaveCount(3);
        details.Trend.Select(week => week.QueryCount).Should().Equal(0, 0, LocationSearchSeed.LowResultZone.Length);
    }

    [Fact]
    public async Task Zone_details_are_not_available_to_an_anonymous_caller()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(
            $"/api/exploration/location-searches/zones/1111/2190?{Period(TimeSpan.FromDays(-1), TimeSpan.FromDays(1))}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Zone_details_are_not_available_to_an_administrator()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(
            $"/api/exploration/location-searches/zones/1111/2190?{Period(TimeSpan.FromDays(-1), TimeSpan.FromDays(1))}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Zone_is_marked_covered_when_a_tour_starting_in_it_was_published_in_the_period()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var overview = await client.GetFromJsonAsync<QueryZonesOverviewDto>(
            $"/api/exploration/location-searches/zones?{Area}&{Period(TimeSpan.FromDays(-15), TimeSpan.FromDays(1))}", JsonOptions);

        overview!.Zones.Should().ContainSingle().Which.IsCovered.Should().BeTrue();
    }

    [Fact]
    public async Task Zone_where_the_only_tour_was_published_before_the_period_has_no_before_and_after()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var quiet = LocationSearchSeed.QuietZoneQuery01.Center;
        await SetPublishedAtAsync(TourSeed.PublishedTourStartingInQuietZone.Id, DateTime.UtcNow.Date.AddDays(-100));

        var details = await client.GetFromJsonAsync<ZoneDetailsDto>(
            $"/api/exploration/location-searches/zones/{ZoneGrid.RowOf(quiet.Latitude)}/{ZoneGrid.ColumnOf(quiet.Latitude, quiet.Longitude)}?{Period(TimeSpan.FromDays(-15), TimeSpan.FromDays(1))}", JsonOptions);

        details!.PublicationImpact.Should().BeNull();
    }

    [Fact]
    public async Task Zone_details_split_the_queries_of_a_covered_zone_at_the_publication_of_its_first_tour_of_the_period()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var center = LocationSearchSeed.LowResultZoneQuery01.Center;
        var row = ZoneGrid.RowOf(center.Latitude);
        var column = ZoneGrid.ColumnOf(center.Latitude, center.Longitude);
        var firstPublishedAt = DateTime.UtcNow.Date.AddDays(-3);
        var earlierQueries = LocationSearchSeed.LowResultZone.Take(4).ToArray();
        await SetPublishedAtAsync(TourSeed.FirstPublishedTourStartingInLowResultZone.Id, firstPublishedAt);
        await SetPublishedAtAsync(TourSeed.SecondPublishedTourStartingInLowResultZone.Id, firstPublishedAt.AddDays(1));
        await SetSearchedAtAsync(earlierQueries.Select(search => search.Id).ToArray(), firstPublishedAt.AddDays(-2));

        var details = await client.GetFromJsonAsync<ZoneDetailsDto>(
            $"/api/exploration/location-searches/zones/{row}/{column}?{Period(TimeSpan.FromDays(-15), TimeSpan.FromDays(1))}", JsonOptions);

        details!.PublicationImpact.Should().NotBeNull();
        details.PublicationImpact!.PublishedAt.Should().BeCloseTo(firstPublishedAt, TimeSpan.FromSeconds(1));
        details.PublicationImpact.QueriesBefore.Should().Be(earlierQueries.Length);
        details.PublicationImpact.QueriesAfter.Should().Be(LocationSearchSeed.LowResultZone.Length - earlierQueries.Length);
    }

    // The domain stamps the current time, so the tests fix the times in the database to split the queries deterministically.
    private async Task SetPublishedAtAsync(Guid tourId, DateTime publishedAt)
    {
        using var context = Factory.CreateContext<ExplorationDbContext>();
        await context.Tours.Where(tour => tour.Id == tourId)
            .ExecuteUpdateAsync(set => set.SetProperty(tour => tour.PublishedAt, publishedAt));
    }

    private async Task SetSearchedAtAsync(Guid[] searchIds, DateTime searchedAt)
    {
        using var context = Factory.CreateContext<ExplorationDbContext>();
        await context.LocationSearches.Where(search => searchIds.Contains(search.Id))
            .ExecuteUpdateAsync(set => set.SetProperty(search => search.SearchedAt, searchedAt));
    }
}
