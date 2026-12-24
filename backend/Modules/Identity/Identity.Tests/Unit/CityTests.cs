using FluentAssertions;
using Identity.Core;
using Shared.Domain.Exceptions;
using Xunit;

namespace Identity.Tests.Unit;

public class CityTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Bulevar oslobođenja 12")]
    [InlineData("Novi Sad 21000")]
    public void City_that_is_empty_or_contains_digits_is_refused(string name)
    {
        var creation = () => new City(name);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void City_name_longer_than_a_hundred_characters_is_refused()
    {
        var creation = () => new City(new string('a', 101));

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void City_name_of_a_hundred_characters_is_accepted()
    {
        var creation = () => new City(new string('a', 100));

        creation.Should().NotThrow();
    }
}
