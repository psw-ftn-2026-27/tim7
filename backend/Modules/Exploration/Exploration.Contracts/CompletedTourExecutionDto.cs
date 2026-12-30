namespace Exploration.Contracts;

public sealed record CompletedTourExecutionDto(Guid TourExecutionId, Guid TourId, string TourName, DateTime CompletedAt);
