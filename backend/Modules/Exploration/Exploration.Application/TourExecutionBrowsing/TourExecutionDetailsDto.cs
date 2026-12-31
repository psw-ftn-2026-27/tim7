namespace Exploration.Application.TourExecutionBrowsing;

// The key points come in tour order, so their locations are the planned path. Without walked periods no path was recorded,
// and the distance says nothing. IsTourPublished tells the page whether the tour's own page can be opened.
public sealed record TourExecutionDetailsDto(
    Guid Id,
    Guid TourId,
    string TourName,
    bool IsTourPublished,
    List<WalkedPeriodDto> WalkedPeriods,
    List<ExecutionKeyPointDto> KeyPoints,
    int MissedHiddenKeyPointCount,
    double DurationInSeconds,
    double DistanceInKilometers);
