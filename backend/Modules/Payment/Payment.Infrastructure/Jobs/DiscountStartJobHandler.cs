using Payment.Application.CartRepricing;
using Shared.Infrastructure.Jobs;

namespace Payment.Infrastructure.Jobs;

internal sealed class DiscountStartJobHandler : IJobHandler
{
    private readonly CartRepricingService _cartRepricingService;

    public DiscountStartJobHandler(CartRepricingService cartRepricingService)
    {
        _cartRepricingService = cartRepricingService;
    }

    public string Kind => DiscountJobScheduler.StartKind;

    public Task HandleAsync(string subjectId)
    {
        return _cartRepricingService.StartDiscountAsync(Guid.Parse(subjectId));
    }
}
