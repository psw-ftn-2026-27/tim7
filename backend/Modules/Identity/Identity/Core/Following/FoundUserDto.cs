namespace Identity.Core.Following;

public sealed record FoundUserDto(Guid Id, string Email, string? FirstName, string? LastName, RelationshipStatus Status);
