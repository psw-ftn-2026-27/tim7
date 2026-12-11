namespace Identity.Core.Following;

// IsMutual tells whether the following holds in both directions (P1).
public sealed record UserDto(Guid Id, string Email, string? FirstName, string? LastName, bool IsMutual);
