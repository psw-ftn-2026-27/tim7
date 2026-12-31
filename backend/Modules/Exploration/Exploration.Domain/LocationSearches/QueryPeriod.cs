using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

// The period an author looks at: both ends belong to it. A time without a zone is read as UTC.
public sealed record QueryPeriod
{
    public DateTime Start { get; private init; }
    public DateTime End { get; private init; }

    private QueryPeriod() { }

    public QueryPeriod(DateTime start, DateTime end)
    {
        start = ToUtc(start);
        end = ToUtc(end);
        if (end < start)
        {
            throw new DomainException("The end of the period cannot be before its start.");
        }

        Start = start;
        End = end;
    }

    private static DateTime ToUtc(DateTime value)
    {
        return value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();
    }
}
