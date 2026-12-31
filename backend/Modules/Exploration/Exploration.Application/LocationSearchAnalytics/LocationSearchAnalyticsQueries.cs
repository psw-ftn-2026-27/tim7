using Exploration.Application.LocationSearches;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.LocationSearchAnalytics;

public sealed class LocationSearchAnalyticsQueries
{
    private readonly ILocationSearchReadRepository _readRepository;

    public LocationSearchAnalyticsQueries(ILocationSearchReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public Task<QueryZonesOverviewDto> GetOverviewAsync(double south, double west, double north, double east, DateTime from, DateTime to)
    {
        var area = new SearchArea(new Location(south, west), new Location(north, east));
        var period = new QueryPeriod(from, to);

        return _readRepository.GetOverviewAsync(
            area.SouthWest.Latitude, area.SouthWest.Longitude, area.NorthEast.Latitude, area.NorthEast.Longitude,
            period.Start, period.End);
    }

    public Task<ZoneDetailsDto> GetZoneDetailsAsync(int row, int column, DateTime from, DateTime to)
    {
        var period = new QueryPeriod(from, to);

        return _readRepository.GetZoneDetailsAsync(row, column, period.Start, period.End);
    }
}
