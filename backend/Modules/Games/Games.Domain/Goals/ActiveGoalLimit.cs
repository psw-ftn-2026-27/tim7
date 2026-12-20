using Shared.Domain.Exceptions;

namespace Games.Domain.Goals;

// The rule that spans several goals of one user: at most five of them are active.
public sealed class ActiveGoalLimit
{
    public const int Max = 5;

    public void EnsureCanAddGoal(IReadOnlyCollection<Goal> activeGoals)
    {
        if (activeGoals.Count >= Max)
        {
            throw new DomainException($"A user can have at most {Max} active goals.");
        }
    }
}
