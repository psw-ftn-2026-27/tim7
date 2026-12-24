namespace Games.Domain.Xp;

// A title the user reached and the time of the gain that crossed its threshold.
public sealed record EarnedTitle
{
    public XpTitle Title { get; private init; }
    public DateTime EarnedAt { get; private init; }

    private EarnedTitle() { }

    internal EarnedTitle(XpTitle title, DateTime earnedAt)
    {
        Title = title;
        EarnedAt = earnedAt;
    }
}
