using Games.Domain.Xp;

namespace Games.Application.XpProgress;

public sealed record EarnedTitleDto(XpTitle Title, DateTime EarnedAt);
