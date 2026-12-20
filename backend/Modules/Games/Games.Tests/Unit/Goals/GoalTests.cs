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

    [Fact]
    public void Xp_activity_raises_the_progress_of_an_xp_goal_by_its_amount()
    {
        var goal = NewGoal(Guid.NewGuid());

        goal.RecordActivity(GoalActivity.XpEarned(30, Now.AddDays(1)));

        goal.Progress.Should().Be(30);
    }

    [Fact]
    public void Solved_challenge_raises_the_progress_of_a_goal_about_that_kind_of_challenge_by_one()
    {
        var goal = new Goal(Guid.NewGuid(), new GoalType(GoalKind.Challenges, ChallengeKind.Quiz), 5, Deadline, Now);

        goal.RecordActivity(GoalActivity.ChallengeSolved(ChallengeKind.Quiz, Now.AddDays(1)));

        goal.Progress.Should().Be(1);
    }

    [Fact]
    public void Activity_that_does_not_match_the_type_of_the_goal_is_not_counted()
    {
        var goal = new Goal(Guid.NewGuid(), new GoalType(GoalKind.Challenges, ChallengeKind.Quiz), 5, Deadline, Now);

        goal.RecordActivity(GoalActivity.ChallengeSolved(ChallengeKind.Location, Now.AddDays(1)));
        goal.RecordActivity(GoalActivity.XpEarned(30, Now.AddDays(1)));
        goal.RecordActivity(GoalActivity.TreasureHuntCompleted(Now.AddDays(1)));

        goal.Progress.Should().Be(0);
    }

    [Fact]
    public void Activity_from_before_the_goal_was_made_is_not_counted()
    {
        var goal = NewGoal(Guid.NewGuid());

        goal.RecordActivity(GoalActivity.XpEarned(30, Now.AddDays(-1)));

        goal.Progress.Should().Be(0);
    }

    [Fact]
    public void Activity_after_the_deadline_is_not_counted()
    {
        var goal = NewGoal(Guid.NewGuid());

        goal.RecordActivity(GoalActivity.XpEarned(30, Deadline.AddDays(1)));

        goal.Progress.Should().Be(0);
    }

    [Fact]
    public void Progress_that_reaches_the_target_fulfills_the_goal_at_the_time_of_the_activity()
    {
        var goal = NewGoal(Guid.NewGuid());
        var activityTime = Now.AddDays(2);

        goal.RecordActivity(GoalActivity.XpEarned(100, activityTime));

        goal.Status.Should().Be(GoalStatus.Fulfilled);
        goal.FulfilledAt.Should().Be(activityTime);
    }

    [Fact]
    public void Target_below_the_progress_is_rejected()
    {
        var userId = Guid.NewGuid();
        var goal = NewGoal(userId);
        goal.RecordActivity(GoalActivity.XpEarned(60, Now.AddDays(1)));

        var change = () => goal.ChangeTargetAndDeadline(userId, 50, Deadline, Now.AddDays(2));

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void Target_equal_to_the_progress_fulfills_the_goal_at_the_time_of_the_change()
    {
        var userId = Guid.NewGuid();
        var goal = NewGoal(userId);
        goal.RecordActivity(GoalActivity.XpEarned(60, Now.AddDays(1)));
        var changeTime = Now.AddDays(2);

        goal.ChangeTargetAndDeadline(userId, 60, Deadline, changeTime);

        goal.Status.Should().Be(GoalStatus.Fulfilled);
        goal.FulfilledAt.Should().Be(changeTime);
    }

    [Fact]
    public void Fulfilled_goal_cannot_be_changed_or_deleted()
    {
        var userId = Guid.NewGuid();
        var goal = NewGoal(userId);
        goal.RecordActivity(GoalActivity.XpEarned(100, Now.AddDays(1)));

        var change = () => goal.ChangeTargetAndDeadline(userId, 200, Deadline, Now.AddDays(2));
        var delete = () => goal.EnsureCanBeDeleted(userId);

        change.Should().Throw<DomainException>();
        delete.Should().Throw<DomainException>();
    }
}
