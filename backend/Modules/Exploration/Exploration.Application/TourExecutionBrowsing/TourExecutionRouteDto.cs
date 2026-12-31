namespace Exploration.Application.TourExecutionBrowsing;

// What the read repository knows about a session; TourExecutionBrowsingQueries adds what the session itself derives.
// It never leaves the server: the hidden key points are only counted in TourExecutionDetailsDto.
public sealed record TourExecutionRouteDto(
    Guid TourId,
    string TourName,
    bool IsTourPublished,
    List<WalkedPeriodDto> WalkedPeriods,
    List<RouteKeyPointDto> KeyPoints,
    List<Guid> HiddenKeyPointIds);
