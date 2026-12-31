namespace Exploration.Application.LocationSearchAnalytics;

public sealed record QueryZonesOverviewDto(
    int TotalQueryCount,
    double? AverageResultCount,
    List<FilterUsageDto> TopFilters,
    List<HighlightedZoneDto> Zones);
