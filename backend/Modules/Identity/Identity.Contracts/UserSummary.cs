namespace Identity.Contracts;

// The profile fields are null for an account made before users had a profile.
public sealed record UserSummary(
    Guid Id, string Email, string? FirstName, string? LastName, DateOnly? BirthDate, string? City);
