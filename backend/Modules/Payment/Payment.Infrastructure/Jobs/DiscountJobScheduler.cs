using Payment.Application.DiscountManagement;
using Shared.Infrastructure.Jobs;

namespace Payment.Infrastructure.Jobs;

internal sealed class DiscountJobScheduler : IDiscountJobScheduler
{
    public const string StartKind = "payment-discount-start";
    public const string EndKind = "payment-discount-end";

    private readonly JobScheduler _jobScheduler;

    public DiscountJobScheduler(JobScheduler jobScheduler)
    {
        _jobScheduler = jobScheduler;
    }

    public Task ScheduleStartAsync(Guid discountId, DateTime startAt)
    {
        return _jobScheduler.ScheduleAsync(StartKind, discountId.ToString(), startAt);
    }

    public Task ScheduleEndAsync(Guid discountId, DateTime endAt)
    {
        return _jobScheduler.ScheduleAsync(EndKind, discountId.ToString(), endAt);
    }

    public Task CancelStartAsync(Guid discountId)
    {
        return _jobScheduler.CancelAsync(StartKind, discountId.ToString());
    }

    public Task CancelEndAsync(Guid discountId)
    {
        return _jobScheduler.CancelAsync(EndKind, discountId.ToString());
    }
}
