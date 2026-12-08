using FluentAssertions;
using Identity.Core;
using Shared.Domain.Exceptions;
using Xunit;

namespace Identity.Tests.Unit;

public class ApplicationUserTests
{
    private static readonly DateOnly Today = new(2026, 12, 6);

    [Theory]
    [InlineData("", "Marković")]
    [InlineData("   ", "Marković")]
    [InlineData("Marko", "")]
    [InlineData("Marko", "   ")]
    public void Account_without_a_first_or_last_name_is_not_created(string firstName, string lastName)
    {
        var creation = () => new ApplicationUser("marko@test.com", firstName, lastName, AnyBirthDate(), AnyCity());

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Account_without_a_birth_date_is_not_created()
    {
        var creation = () => new ApplicationUser("marko@test.com", "Marko", "Marković", null!, AnyCity());

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Account_without_a_city_is_not_created()
    {
        var creation = () => new ApplicationUser("marko@test.com", "Marko", "Marković", AnyBirthDate(), null!);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("", "Petrović")]
    [InlineData("   ", "Petrović")]
    [InlineData("Petar", "")]
    [InlineData("Petar", "   ")]
    public void Profile_update_that_would_leave_the_first_or_last_name_empty_is_refused(string firstName, string lastName)
    {
        var user = CreateUser();

        var update = () => user.UpdateProfile(firstName, lastName, AnyBirthDate(), AnyCity());

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Profile_update_that_would_leave_the_birth_date_empty_is_refused()
    {
        var user = CreateUser();

        var update = () => user.UpdateProfile("Petar", "Petrović", null!, AnyCity());

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Profile_update_that_would_leave_the_city_empty_is_refused()
    {
        var user = CreateUser();

        var update = () => user.UpdateProfile("Petar", "Petrović", AnyBirthDate(), null!);

        update.Should().Throw<DomainException>();
    }

    private static ApplicationUser CreateUser()
    {
        return new ApplicationUser("marko@test.com", "Marko", "Marković", AnyBirthDate(), AnyCity());
    }

    private static BirthDate AnyBirthDate()
    {
        return new BirthDate(new DateOnly(1998, 4, 12), Today);
    }

    private static City AnyCity()
    {
        return new City("Novi Sad");
    }
}
