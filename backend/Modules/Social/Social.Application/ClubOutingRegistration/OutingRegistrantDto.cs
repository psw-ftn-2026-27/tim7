namespace Social.Application.ClubOutingRegistration;

public sealed record OutingRegistrantDto(Guid UserId, string? Email, DateTime RegisteredAt);
