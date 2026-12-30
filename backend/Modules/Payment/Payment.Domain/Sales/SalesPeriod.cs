using Shared.Domain.Exceptions;

namespace Payment.Domain.Sales;

// Both days belong to the period. Days and weeks are counted in UTC.
public sealed record SalesPeriod
{
    public DateOnly Start { get; }
    public DateOnly End { get; }

    public SalesPeriod(DateOnly start, DateOnly end)
    {
        if (start > end)
        {
            throw new DomainException("A sales period cannot start after it ends.");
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
    public List<SalesPeriod> Weeks()
    {
        var weeks = new List<SalesPeriod>();
        var weekStart = Start;
        var daysUntilSunday = (7 - (int)Start.DayOfWeek) % 7;
        while (End.DayNumber - weekStart.DayNumber > daysUntilSunday)
        {
            var sunday = weekStart.AddDays(daysUntilSunday);
            weeks.Add(new SalesPeriod(weekStart, sunday));
            weekStart = sunday.AddDays(1);
            daysUntilSunday = 6;
        }

        weeks.Add(new SalesPeriod(weekStart, End));
        return weeks;
    }
}
