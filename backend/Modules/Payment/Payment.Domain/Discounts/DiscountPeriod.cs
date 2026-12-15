using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed record DiscountPeriod
{
    public const int MaxLengthInDays = 14;

    public DateTime Start { get; private init; }
    public DateTime End { get; private init; }

    private DiscountPeriod() { }

    public DiscountPeriod(DateTime start, DateTime end)
    {
        if (end <= start)
        {
            throw new DomainException("A discount must end after it starts.");
        }
        if (end > start.AddDays(MaxLengthInDays))
        {
            throw new DomainException($"A discount can last at most {MaxLengthInDays} days.");
        }

        Start = start;
        End = end;
    }

    // The end is exclusive, so a period that starts exactly when another ends does not overlap it.
    public bool Overlaps(DiscountPeriod other)
    {
        return Start < other.End && other.Start < End;
    }

    public DiscountPeriod Preceding()
    {
        return new DiscountPeriod(Start - (End - Start), Start);
    }
}
