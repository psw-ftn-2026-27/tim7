using Games.Domain.Xp;

namespace Games.Application.XpProgress;

// CurrentTitle is null below the first threshold, XpToNextTitle is null at the highest title and
// FirstGainAt is null while there is no gain.
public sealed record XpOverviewDto(
    int TotalXp,
    XpTitle? CurrentTitle,
    int? XpToNextTitle,
    DateTime? FirstGainAt,
    List<EarnedTitleDto> EarnedTitles);
