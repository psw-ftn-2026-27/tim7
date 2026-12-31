namespace Exploration.Application.PostcardAnalytics;

// Both days are inclusive; the first and the last week keep only the days inside the chosen period.
public sealed record WeeklyPostcardsDto(DateOnly Start, DateOnly End, int PostcardCount);
