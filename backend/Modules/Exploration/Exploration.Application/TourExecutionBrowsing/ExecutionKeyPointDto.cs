using Exploration.Application.Tours;

namespace Exploration.Application.TourExecutionBrowsing;

// A reached key point has the time of arrival; one that is neither reached nor missed is still ahead in an active session.
public sealed record ExecutionKeyPointDto(
    Guid Id,
    string Name,
    LocationDto Location,
    DateTime? CompletedAt,
    bool IsMissed);
