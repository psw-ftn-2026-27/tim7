namespace Exploration.Application.TourExecutionTracking;

// A key point the tourist completed in the active session; only a completed key point carries its secret.
// The description is the transcript shown while its recording plays.
public sealed record CompletedKeyPointDto(
    Guid Id,
    int Order,
    string Name,
    string Description,
    DateTime CompletedAt,
    string? Secret);
