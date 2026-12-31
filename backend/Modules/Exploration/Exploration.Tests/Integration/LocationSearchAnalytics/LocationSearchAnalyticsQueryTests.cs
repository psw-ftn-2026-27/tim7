using System.Net;
using System.Net.Http.Json;
using Exploration.Application.LocationSearchAnalytics;
using Exploration.Infrastructure.Persistence.LocationSearches;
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
}
