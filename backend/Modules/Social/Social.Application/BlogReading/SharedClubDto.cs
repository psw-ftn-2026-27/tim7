namespace Social.Application.BlogReading;

// An active club in which both the reader and the user take part as owner, moderator or member.
public sealed record SharedClubDto(Guid UserId, string ClubName);
