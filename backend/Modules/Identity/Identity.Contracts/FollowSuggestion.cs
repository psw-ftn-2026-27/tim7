namespace Identity.Contracts;

// A person suggested to follow, with how many of the people the user follows follow them.
public sealed record FollowSuggestion(Guid Id, string Email, string? FirstName, string? LastName, int MutualConnections);
