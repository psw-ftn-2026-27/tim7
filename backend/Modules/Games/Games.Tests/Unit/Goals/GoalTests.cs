using FluentAssertions;
using Games.Domain.Goals;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.Goals;

public class GoalTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Deadline = new(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc);

    private static Goal NewGoal(Guid userId) => new(userId, new GoalType(GoalKind.Xp, null), 100, Deadline, Now);

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Target_value_of_zero_or_less_is_rejected(int target)
    {
        var create = () => new Goal(Guid.NewGuid(), new GoalType(GoalKind.Xp, null), target, Deadline, Now);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Deadline_that_is_not_in_the_future_is_rejected_when_the_goal_is_made()
    {
        var create = () => new Goal(Guid.NewGuid(), new GoalType(GoalKind.Xp, null), 100, Now, Now);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Deadline_that_is_not_in_the_future_is_rejected_when_the_goal_is_changed()
    {
        var userId = Guid.NewGuid();
        var goal = NewGoal(userId);

        var change = () => goal.ChangeTargetAndDeadline(userId, 200, Now, Now);

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void Sixth_active_goal_of_a_user_is_rejected()
    {
        var userId = Guid.NewGuid();
        var activeGoals = Enumerable.Range(0, 5).Select(_ => NewGoal(userId)).ToList();

        var add = () => new ActiveGoalLimit().EnsureCanAddGoal(activeGoals);

        add.Should().Throw<DomainException>();
    }

    [Fact]
    public void Goal_of_another_user_cannot_be_changed_or_deleted()
    {
        var goal = NewGoal(Guid.NewGuid());

        var change = () => goal.ChangeTargetAndDeadline(Guid.NewGuid(), 200, Deadline, Now);
        var delete = () => goal.EnsureCanBeDeleted(Guid.NewGuid());

        change.Should().Throw<DomainException>();
        delete.Should().Throw<DomainException>();
    }

    [Fact]
    public void Expired_goal_cannot_be_changed_or_deleted()
    {
        var userId = Guid.NewGuid();
        var goal = NewGoal(userId);
        goal.Expire(Deadline);

        var change = () => goal.ChangeTargetAndDeadline(userId, 200, Deadline.AddDays(1), Now);
        var delete = () => goal.EnsureCanBeDeleted(userId);

        change.Should().Throw<DomainException>();
        delete.Should().Throw<DomainException>();
    }

    [Fact]
    public void Expiry_turns_an_active_goal_into_an_expired_one()
    {
        var goal = NewGoal(Guid.NewGuid());

        goal.Expire(Deadline);

        goal.Status.Should().Be(GoalStatus.Expired);
    }
}
