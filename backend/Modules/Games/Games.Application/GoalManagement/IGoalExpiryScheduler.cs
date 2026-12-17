namespace Games.Application.GoalManagement;

public interface IGoalExpiryScheduler
{
    // Scheduling again for the same goal moves the expiry.
    Task ScheduleExpiryAsync(Guid goalId, DateTime deadline);
    Task CancelExpiryAsync(Guid goalId);
}
