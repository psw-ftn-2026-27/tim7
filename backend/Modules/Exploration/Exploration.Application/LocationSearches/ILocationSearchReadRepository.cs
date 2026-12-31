using Exploration.Application.LocationSearchAnalytics;

namespace Exploration.Application.LocationSearches;

public interface ILocationSearchReadRepository
{
    Task<QueryZonesOverviewDto> GetOverviewAsync(double south, double west, double north, double east, DateTime from, DateTime to);
    Task<ZoneDetailsDto> GetZoneDetailsAsync(int row, int column, DateTime from, DateTime to);
}
