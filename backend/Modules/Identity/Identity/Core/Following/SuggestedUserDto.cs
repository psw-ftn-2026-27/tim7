namespace Identity.Core.Following;

// MutualConnections counts the people the user follows who follow the suggested person.
public sealed record SuggestedUserDto(Guid Id, string Email, string? FirstName, string? LastName, int MutualConnections);
