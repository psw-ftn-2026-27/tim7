using Exploration.Application.LocationSearchAnalytics;
using Exploration.Application.LocationSearches;
using Exploration.Domain.Tours;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.LocationSearches;

internal sealed class LocationSearchReadRepository : ILocationSearchReadRepository
{
    private const int MinQueriesForHighlight = 10;
    private const double MaxAverageResultsForHighlight = 3;
    private const int TopCount = 10;

    private readonly ExplorationDbContext _dbContext;

    public LocationSearchReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // The searches of the area and period are projected to plain rows and grouped in memory, because
    // the grid cell of a search is computed in code.
    public async Task<QueryZonesOverviewDto> GetOverviewAsync(double south, double west, double north, double east, DateTime from, DateTime to)
    {
        var searches = await ReadAsync(from, to, search =>
            search.Center.Latitude >= south && search.Center.Latitude <= north
            && search.Center.Longitude >= west && search.Center.Longitude <= east);

        var zones = searches
            .GroupBy(search => (Row: ZoneGrid.RowOf(search.Latitude), Column: ZoneGrid.ColumnOf(search.Latitude, search.Longitude)))
            .Where(group => group.Count() >= MinQueriesForHighlight && group.Average(search => search.ResultCount) < MaxAverageResultsForHighlight)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key.Row).ThenBy(group => group.Key.Column)
            .Select(group =>
            {
                var bounds = ZoneGrid.BoundsOf(group.Key.Row, group.Key.Column);
                return new HighlightedZoneDto(group.Key.Row, group.Key.Column, bounds.South, bounds.West, bounds.North, bounds.East, group.Count());
            })
            .ToList();

        double? average = searches.Count == 0
            ? null
            : Math.Round(searches.Average(search => search.ResultCount), 2, MidpointRounding.AwayFromZero);

        var filters = CountDifficulties(searches).Concat(CountTags(searches)).Concat(CountPriceRanges(searches))
            .OrderByDescending(filter => filter.QueryCount).ThenBy(filter => filter.Kind).ThenBy(filter => filter.Value)
            .Take(TopCount)
            .ToList();

        return new QueryZonesOverviewDto(searches.Count, average, filters, zones);
    }

    public async Task<ZoneDetailsDto> GetZoneDetailsAsync(int row, int column, DateTime from, DateTime to)
    {
        var bounds = ZoneGrid.BoundsOf(row, column);
        const double margin = 1e-9;
        var candidates = await ReadAsync(from, to, search =>
            search.Center.Latitude >= bounds.South - margin && search.Center.Latitude < bounds.North + margin
            && search.Center.Longitude >= bounds.West - margin && search.Center.Longitude < bounds.East + margin);
        var searches = candidates
            .Where(search => ZoneGrid.RowOf(search.Latitude) == row && ZoneGrid.ColumnOf(search.Latitude, search.Longitude) == column)
            .ToList();

        var week = TimeSpan.FromDays(7);
        var weekCount = Math.Max(1, (int)Math.Ceiling((to - from) / week));
        var trend = Enumerable.Range(0, weekCount)
            .Select(index => new WeeklyTrendDto(from + index * week, 0))
            .ToList();
        foreach (var search in searches)
        {
            var index = Math.Min((int)((search.SearchedAt - from) / week), weekCount - 1);
            trend[index] = trend[index] with { QueryCount = trend[index].QueryCount + 1 };
        }

        return new ZoneDetailsDto(
            searches.Count,
            CountTags(searches).OrderByDescending(tag => tag.QueryCount).ThenBy(tag => tag.Value).Take(TopCount).ToList(),
            CountDifficulties(searches).OrderByDescending(difficulty => difficulty.QueryCount).ThenBy(difficulty => difficulty.Value).ToList(),
            trend);
    }

    private Task<List<SearchRow>> ReadAsync(DateTime from, DateTime to,
        System.Linq.Expressions.Expression<Func<Exploration.Domain.LocationSearches.LocationSearch, bool>> place)
    {
        return _dbContext.LocationSearches
            .Where(search => search.SearchedAt >= from && search.SearchedAt <= to)
            .Where(place)
            .Select(search => new SearchRow(
                search.Center.Latitude,
                search.Center.Longitude,
                search.ResultCount,
                search.SearchedAt,
                search.Difficulties,
                search.Tags,
                search.MinPrice,
                search.MaxPrice))
            .ToListAsync();
    }

    // A search counts once for each filter value, even when a tag is repeated in it.
    private static IEnumerable<FilterUsageDto> CountDifficulties(List<SearchRow> searches)
    {
        return searches
            .SelectMany(search => (search.Difficulties ?? []).Distinct())
            .GroupBy(difficulty => difficulty)
            .Select(group => new FilterUsageDto("Difficulty", group.Key.ToString(), group.Count()));
    }

    private static IEnumerable<FilterUsageDto> CountTags(List<SearchRow> searches)
    {
        return searches
            .SelectMany(search => (search.Tags ?? []).Distinct())
            .GroupBy(tag => tag)
            .Select(group => new FilterUsageDto("Tag", group.Key, group.Count()));
    }

    private static IEnumerable<FilterUsageDto> CountPriceRanges(List<SearchRow> searches)
    {
        return searches
            .Where(search => search.MinPrice is not null || search.MaxPrice is not null)
            .GroupBy(search => $"{search.MinPrice}-{search.MaxPrice}")
            .Select(group => new FilterUsageDto("PriceRange", group.Key, group.Count()));
    }

    private sealed record SearchRow(
        double Latitude,
        double Longitude,
        int ResultCount,
        DateTime SearchedAt,
        List<TourDifficulty>? Difficulties,
        List<string>? Tags,
        int? MinPrice,
        int? MaxPrice);
}
