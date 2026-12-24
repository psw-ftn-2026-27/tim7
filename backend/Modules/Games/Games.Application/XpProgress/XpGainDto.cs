using Games.Domain.Xp;

namespace Games.Application.XpProgress;

public sealed record XpGainDto(XpSource Source, int Amount, DateTime GainedAt);
