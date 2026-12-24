using Exploration.Application.Tours;

namespace Exploration.Application.TourExecutionTracking;

// HasNarration and RecordedKeyPointIds let the page load the recordings ahead; it offers only the completed ones (P3).
public sealed record ActiveTourExecutionDto(
    Guid Id,
    Guid TourId,
    string TourName,
    LocationDto LastKnownLocation,
    List<CompletedKeyPointDto> CompletedKeyPoints,
    TourExecutionKeyPointDto? NextKeyPoint,
    bool HasNarration,
    List<Guid> RecordedKeyPointIds);
