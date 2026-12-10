namespace Payment.Application.DiscountManagement;

// Schedules the jobs that change the prices in the carts when a discount starts and when it ends. Times are UTC.
// Scheduling a discount's job again moves it; cancelling a job that is not waiting is not an error.
public interface IDiscountJobScheduler
{
    Task ScheduleStartAsync(Guid discountId, DateTime startAt);
    Task ScheduleEndAsync(Guid discountId, DateTime endAt);
    Task CancelStartAsync(Guid discountId);
    Task CancelEndAsync(Guid discountId);
}
