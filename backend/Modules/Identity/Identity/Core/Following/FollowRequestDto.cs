using Identity.Core.Connections;

namespace Identity.Core.Following;

public sealed record FollowRequestDto(Guid UserId, string Email, string? FirstName, string? LastName, FollowRequestStatus Status);
