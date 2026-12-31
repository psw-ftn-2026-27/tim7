namespace Exploration.Application.LocationSearchAnalytics;

// For a covered zone: when the first tour of the period was published there, and how many queries the zone
// had in the period before and after that moment.
public sealed record PublicationImpactDto(DateTime PublishedAt, int QueriesBefore, int QueriesAfter);
