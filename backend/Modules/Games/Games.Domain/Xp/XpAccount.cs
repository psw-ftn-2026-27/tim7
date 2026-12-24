using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.Xp;

// The XP a user has gathered in games and the titles it brought. One account per user, referred to by ID only.
public sealed class XpAccount : AggregateRoot
{
    // Ordered by threshold, ascending.
    private static readonly (XpTitle Title, int Threshold)[] Thresholds =
    [
        (XpTitle.Pathfinder, 100),
        (XpTitle.Trailblazer, 500),
        (XpTitle.CityLegend, 1500)
    ];

    private readonly List<XpGain> _gains = [];
    private readonly List<EarnedTitle> _earnedTitles = [];

    public Guid UserId { get; private set; }
    public IReadOnlyList<XpGain> Gains => _gains;
    public IReadOnlyList<EarnedTitle> EarnedTitles => _earnedTitles;

    public int TotalXp => _gains.Sum(gain => gain.Amount);

    // Empty until the first gain.
    public DateTime? FirstGainAt => _gains.Count == 0 ? null : _gains.Min(gain => gain.GainedAt);

    // Null below the first threshold.
    public XpTitle? CurrentTitle
    {
        get
        {
            var reached = Thresholds.Where(item => item.Threshold <= TotalXp).ToList();
            return reached.Count == 0 ? null : reached[^1].Title;
        }
    }

    // Null once the highest title is reached.
    public int? XpToNextTitle
    {
        get
        {
            var next = Thresholds.Where(item => item.Threshold > TotalXp).ToList();
            return next.Count == 0 ? null : next[0].Threshold - TotalXp;
        }
    }

    private XpAccount() { }

    public XpAccount(Guid userId) : base(Guid.NewGuid())
    {
        UserId = userId;
    }

    // A gain of zero is not recorded. Every title whose threshold the gain crosses gets the time of the gain.
    public void EarnXp(XpSource source, int amount, DateTime now)
    {
        if (amount < 0)
        {
            throw new DomainException("Earned XP cannot be negative.");
        }
        if (amount == 0)
        {
            return;
        }

        var totalBefore = TotalXp;
        _gains.Add(new XpGain(source, amount, now));
        var totalAfter = totalBefore + amount;

        foreach (var (title, threshold) in Thresholds)
        {
            if (totalBefore < threshold && threshold <= totalAfter)
            {
                _earnedTitles.Add(new EarnedTitle(title, now));
            }
        }
    }
}
