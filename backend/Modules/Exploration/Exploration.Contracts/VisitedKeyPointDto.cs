namespace Exploration.Contracts;

// Carries no secret. IsPublic tells whether the key point may be shown to someone who has not walked the tour.
public sealed record VisitedKeyPointDto(Guid KeyPointId, int Order, string Name, double Latitude, double Longitude, bool IsPublic);
