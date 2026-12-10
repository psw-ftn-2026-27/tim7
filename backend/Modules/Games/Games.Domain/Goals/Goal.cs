using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.Goals;

// One personal goal of a user. The owner is referred to by ID only.
public sealed class Goal : AggregateRoot
{
    public Guid UserId { get; private set; }
    public GoalType Type { get; private set; }
    public int TargetValue { get; private set; }
    public DateTime Deadline { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public GoalStatus Status { get; private set; }
    public int Progress { get; private set; }
    public DateTime? FulfilledAt { get; private set; }

    private Goal()
    {
        Type = null!;
    }

    public Goal(Guid userId, GoalType goalType, int target, DateTime deadline, DateTime now) : base(Guid.NewGuid())
    {
        EnsureValid(target, deadline, now);

        UserId = userId;
        Type = goalType;
        TargetValue = target;
        Deadline = deadline.ToUniversalTime();
        CreatedAt = now;
        Status = GoalStatus.Active;
    }

    // Only the deadline and the target value can change; the type stays.
    public void ChangeTargetAndDeadline(Guid userId, int target, DateTime deadline, DateTime now)
    {
        EnsureActiveAndOwnedBy(userId);
        EnsureValid(target, deadline, now);
        if (target < Progress)
        {
            throw new DomainException("The target value cannot be less than the current progress.");
        }

        TargetValue = target;
        Deadline = deadline.ToUniversalTime();
        FulfillIfReached(now);
    }

    // Counts only an activity of the goal's type that happened after the goal was made and not after its deadline.
    public void RecordActivity(GoalActivity activity)
    {
        if (Status != GoalStatus.Active
            || activity.Type != Type
            || activity.OccurredAt < CreatedAt
            || activity.OccurredAt > Deadline)
        {
            return;
        }

        Progress += activity.Amount;
        FulfillIfReached(activity.OccurredAt);
    }

    public void EnsureCanBeDeleted(Guid userId)
    {
        EnsureActiveAndOwnedBy(userId);
    }

    // A goal that is no longer active stays as it is, so repeating the job does no harm.
    public void Expire(DateTime now)
    {
        if (Status != GoalStatus.Active)
        {
            return;
        }

        Status = GoalStatus.Expired;
    }

    private void FulfillIfReached(DateTime at)
    {
        if (Progress >= TargetValue)
        {
            Status = GoalStatus.Fulfilled;
            FulfilledAt = at;
        }
    }

    private void EnsureActiveAndOwnedBy(Guid userId)
    {
        if (UserId != userId)
        {
            throw new DomainException("The goal belongs to another user.");
        }
        if (Status != GoalStatus.Active)
        {
            throw new DomainException("Only an active goal can be changed or deleted.");
        }
    }

    private static void EnsureValid(int target, DateTime deadline, DateTime now)
    {
        if (target <= 0)
        {
            throw new DomainException("The target value must be greater than zero.");
        }
        if (deadline.Kind == DateTimeKind.Unspecified)
        {
            throw new DomainException("The deadline must state its time zone.");
        }
        if (deadline.ToUniversalTime() <= now)
        {
            throw new DomainException("The deadline must be in the future.");
        }
    }
}
