namespace Games.Application.Goals;

// One entry per kind of goal. The average is over all fulfilled goals, from creation to fulfilment, and null without any.
public sealed record GoalStatisticsDto(List<GoalKindStatisticsDto> ByKind, double? AverageFulfillmentHours);
