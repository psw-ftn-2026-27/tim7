using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Blogs;
using Xunit;

namespace Social.Tests.Unit.Blogs;

public class CityTests
{
    [Theory]
    [InlineData("Novi Sad", "novi sad")]
    [InlineData("Novi Sad", "  NOVI SAD  ")]
    [InlineData(" novi Sad", "Novi sad ")]
    public void Cities_that_differ_only_in_letter_case_and_outer_spaces_are_the_same_city(string name, string otherName)
    {
        var city = new City(name);

        city.Should().Be(new City(otherName));
    }

    [Theory]
    [InlineData("Novi Sad", "Novi")]
    [InlineData("Novi Sad", "NoviSad")]
    public void Cities_with_different_names_are_different_cities(string name, string otherName)
    {
        var city = new City(name);

        city.Should().NotBe(new City(otherName));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void City_requires_a_name_of_at_most_one_hundred_characters(int length)
    {
        var creation = () => new City(new string('a', length));

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void City_name_of_only_spaces_is_rejected()
    {
        var creation = () => new City("   ");

        creation.Should().Throw<DomainException>();
    }
}
