using Shared.Domain.Exceptions;

namespace Games.Domain.Goals;

// What a goal counts. Only a goal about challenges names the kind of challenge.
public sealed record GoalType
{
    public GoalKind Kind { get; private set; }
    public ChallengeKind? ChallengeKind { get; private set; }

    public GoalType(GoalKind kind, ChallengeKind? challengeKind)
    {
        if (kind == GoalKind.Challenges && challengeKind is null)
        {
            throw new DomainException("A goal about challenges must name the kind of challenge.");
        }
        if (kind != GoalKind.Challenges && challengeKind is not null)
        {
            throw new DomainException("Only a goal about challenges names a kind of challenge.");
        }

        Kind = kind;
        ChallengeKind = challengeKind;
    }
}
