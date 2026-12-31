using Exploration.Application.Tours;

namespace Exploration.Application.TourExecutionTracking;

// PostcardId is the postcard the tourist came from, if any.
public sealed record StartTourDto(Guid TourId, LocationDto StartLocation, Guid? PostcardId = null);
