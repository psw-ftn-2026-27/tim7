using Shared.Domain.Exceptions;

namespace Identity.Core;

// Only the name of a city or a settlement: a street and a number would bring digits with them.
public sealed record City
{
    private const int MaxNameLength = 100;

    public string Name { get; private init; } = null!;

    private City() { }

    public City(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A city name is required.");
        }
        if (name.Any(char.IsDigit))
        {
            throw new DomainException("A city name cannot contain digits, only the name of a city or a settlement.");
        }
        if (name.Length > MaxNameLength)
        {
            throw new DomainException($"A city name cannot be longer than {MaxNameLength} characters.");
        }

        Name = name;
    }
}
