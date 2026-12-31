using Exploration.Application.Tours;

namespace Exploration.Application.TourExecutionBrowsing;

// The path walked in one active period; the paths of two periods are not connected, because a pause lies between them.
public sealed record WalkedPeriodDto(List<LocationDto> Path);
