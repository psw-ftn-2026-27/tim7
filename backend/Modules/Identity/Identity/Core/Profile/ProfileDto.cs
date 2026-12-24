namespace Identity.Core.Profile;

public sealed record ProfileDto(string Email, string? FirstName, string? LastName, DateOnly? BirthDate, string? City);
