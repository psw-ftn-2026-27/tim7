namespace Payment.Application.SalesAnalytics;

// Both days are inclusive; the first and the last week keep only the days inside the chosen period.
public sealed record WeeklyRevenueDto(DateOnly Start, DateOnly End, int Revenue);
