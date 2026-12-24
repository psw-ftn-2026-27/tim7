using Shared.Domain.Exceptions;

namespace Social.Domain.Blogs;

// Social's own city of a blog; Identity's City is reachable only through its contract.
// Two cities are the same city when their comparison names match (rule P2).
public sealed record City
{
    private const int MaxNameLength = 100;

    public string Name { get; private init; } = null!;
    public string ComparisonName { get; private init; } = null!;

    private City() { }

    public City(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A city name is required.");
        }
        var trimmed = name.Trim();
        if (trimmed.Length > MaxNameLength)
        {
            throw new DomainException($"A city name cannot be longer than {MaxNameLength} characters.");
        }

        Name = trimmed;
        ComparisonName = trimmed.ToLowerInvariant();
    }

    public bool Equals(City? other)
    {
        return other is not null && ComparisonName == other.ComparisonName;
    }

    public override int GetHashCode()
    {
        return ComparisonName.GetHashCode();
    }
}
