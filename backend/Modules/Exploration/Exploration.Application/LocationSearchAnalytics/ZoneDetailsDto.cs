namespace Exploration.Application.LocationSearchAnalytics;

public sealed record ZoneDetailsDto(
    int QueryCount,
    List<FilterUsageDto> TopTags,
    List<FilterUsageDto> TopDifficulties,
    List<WeeklyTrendDto> Trend,
    PublicationImpactDto? PublicationImpact);
