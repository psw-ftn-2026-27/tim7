namespace Games.Domain.Xp;

// One recording of XP: where it came from, how much and when.
public sealed record XpGain
{
    public XpSource Source { get; private init; }
    public int Amount { get; private init; }
    public DateTime GainedAt { get; private init; }

    private XpGain() { }

    internal XpGain(XpSource source, int amount, DateTime gainedAt)
    {
        Source = source;
        Amount = amount;
        GainedAt = gainedAt;
    }
}
