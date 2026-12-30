namespace Social.Application.TourBlogPreparation;

public sealed record WaitingTourBlogDto(Guid TourExecutionId, string TourName, DateTime CompletedAt);
