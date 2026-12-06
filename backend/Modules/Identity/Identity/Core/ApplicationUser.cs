using Microsoft.AspNetCore.Identity;
using Shared.Domain.Exceptions;

namespace Identity.Core;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    // The profile is empty only for accounts made before users had one; new accounts always get it.
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public BirthDate? BirthDate { get; private set; }
    public City? City { get; private set; }

    public ApplicationUser() { }

    public ApplicationUser(string email, string firstName, string lastName, BirthDate birthDate, City city)
    {
        UserName = email;
        Email = email;
        UpdateProfile(firstName, lastName, birthDate, city);
    }

    public void UpdateProfile(string firstName, string lastName, BirthDate birthDate, City city)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new DomainException("A first name is required.");
        }
        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new DomainException("A last name is required.");
        }
        if (birthDate is null)
        {
            throw new DomainException("A birth date is required.");
        }
        if (city is null)
        {
            throw new DomainException("A city is required.");
        }

        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        City = city;
    }
}
