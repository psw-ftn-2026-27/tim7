using Exploration.Application.Tours;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed record RouteKeyPointDto(Guid Id, string Name, LocationDto Location, DateTime? CompletedAt);
