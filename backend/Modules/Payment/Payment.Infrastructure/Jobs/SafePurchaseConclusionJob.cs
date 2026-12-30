using Payment.Application.SafePurchaseConclusion;
using Shared.Infrastructure.Jobs;

namespace Payment.Infrastructure.Jobs;

internal sealed class SafePurchaseConclusionJob : IRecurringJobHandler
{
    public const string Kind = "payment-safe-purchase-conclusion";
    // At the start of every hour.
    public const string CronSchedule = "0 * * * *";

    private readonly SafePurchaseConclusionService _conclusionService;

    public SafePurchaseConclusionJob(SafePurchaseConclusionService conclusionService)
    {
        _conclusionService = conclusionService;
    }

    public Task RunAsync()
    {
        return _conclusionService.ConcludeDueSafePurchasesAsync();
    }
}
