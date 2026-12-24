namespace Identity.Core.Profile;

public sealed record UpdateProfileDto(string FirstName, string LastName, DateOnly? BirthDate, string City);
