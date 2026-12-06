using Shared.Domain.Exceptions;

namespace Identity.Core;

public sealed record BirthDate
{
    public DateOnly Value { get; private init; }

    private BirthDate() { }

    // The value is nullable because a request may leave the date out, and a missing date is refused here.
    public BirthDate(DateOnly? value, DateOnly today)
    {
        if (value is null)
        {
            throw new DomainException("A birth date is required.");
        }
        if (value > today)
        {
            throw new DomainException("A birth date cannot be in the future.");
        }

        Value = value.Value;
    }
}
