namespace Exploration.Application.LocationSearchAnalytics;

// A zone is a cell of the fixed grid, identified by its row and column. The bounds let the map draw it.
// A zone is covered when a tour whose first key point lies in it was published in the chosen period.
public sealed record HighlightedZoneDto(
    int Row,
    int Column,
    double SouthLatitude,
    double WestLongitude,
    double NorthLatitude,
    double EastLongitude,
    int QueryCount,
    bool IsCovered);
