using FluentAssertions;
using Identity.Core;
using Shared.Domain.Exceptions;
using Xunit;

namespace Identity.Tests.Unit;

public class BirthDateTests
{
    private static readonly DateOnly Today = new(2026, 12, 6);

    [Fact]
    public void Missing_birth_date_is_refused()
    {
        var creation = () => new BirthDate(null, Today);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Birth_date_after_today_is_refused()
    {
        var creation = () => new BirthDate(Today.AddDays(1), Today);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Birth_date_of_today_is_accepted()
    {
        var creation = () => new BirthDate(Today, Today);

        creation.Should().NotThrow();
    }
}
