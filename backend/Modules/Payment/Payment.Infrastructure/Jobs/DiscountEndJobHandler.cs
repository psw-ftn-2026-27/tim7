using Payment.Application.CartRepricing;
using Shared.Infrastructure.Jobs;

namespace Payment.Infrastructure.Jobs;

internal sealed class DiscountEndJobHandler : IJobHandler
{
    private readonly CartRepricingService _cartRepricingService;

    public DiscountEndJobHandler(CartRepricingService cartRepricingService)
    {
        _cartRepricingService = cartRepricingService;
    }

    public string Kind => DiscountJobScheduler.EndKind;

    public Task HandleAsync(string subjectId)
    {
        return _cartRepricingService.EndDiscountAsync(Guid.Parse(subjectId));
    }
}
