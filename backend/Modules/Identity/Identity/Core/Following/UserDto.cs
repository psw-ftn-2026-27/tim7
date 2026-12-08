namespace Identity.Core.Following;

public sealed record UserDto(Guid Id, string Email, string? FirstName, string? LastName);
