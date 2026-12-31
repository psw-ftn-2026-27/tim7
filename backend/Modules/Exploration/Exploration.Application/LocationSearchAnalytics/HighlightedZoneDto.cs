namespace Exploration.Application.LocationSearchAnalytics;

// A zone is a cell of the fixed grid, identified by its row and column. The bounds let the map draw it.
public sealed record HighlightedZoneDto(
    int Row,
    int Column,
    double SouthLatitude,
    double WestLongitude,
    double NorthLatitude,
    double EastLongitude,
    int QueryCount);
