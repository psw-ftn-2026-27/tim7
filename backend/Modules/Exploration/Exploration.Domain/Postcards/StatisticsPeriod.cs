using Shared.Domain.Exceptions;

namespace Exploration.Domain.Postcards;

// Both days belong to the period. Days and weeks are counted in UTC.
public sealed record StatisticsPeriod
{
    public DateOnly Start { get; }
    public DateOnly End { get; }

    public StatisticsPeriod(DateOnly start, DateOnly end)
    {
        if (start > end)
        {
            throw new DomainException("A statistics period cannot start after it ends.");
        }

        Start = start;
        End = end;
    }

    public bool Contains(DateTime moment)
    {
        var day = DateOnly.FromDateTime(moment);
        return Start <= day && day <= End;
    }

    // Weeks run from Monday to Sunday; the first and the last one keep only the days inside the period.
    public List<StatisticsPeriod> Weeks()
    {
        var weeks = new List<StatisticsPeriod>();
        var weekStart = Start;
        var daysUntilSunday = (7 - (int)Start.DayOfWeek) % 7;
        while (End.DayNumber - weekStart.DayNumber > daysUntilSunday)
        {
            var sunday = weekStart.AddDays(daysUntilSunday);
            weeks.Add(new StatisticsPeriod(weekStart, sunday));
            weekStart = sunday.AddDays(1);
            daysUntilSunday = 6;
        }

        weeks.Add(new StatisticsPeriod(weekStart, End));
        return weeks;
    }
}
