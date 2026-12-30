using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.SafePurchasing;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/safe-purchases")]
[Authorize(Roles = "explorer")]
public sealed class SafePurchasingController : ControllerBase
{
    private readonly SafePurchasingService _purchasingService;
    private readonly SafePurchasingQueries _purchasingQueries;

    public SafePurchasingController(SafePurchasingService purchasingService, SafePurchasingQueries purchasingQueries)
    {
        _purchasingService = purchasingService;
        _purchasingQueries = purchasingQueries;
    }

    [HttpGet("expiring")]
    public async Task<ActionResult<List<ExpiringSafePurchaseDto>>> GetExpiringSafePurchases()
    {
        return await _purchasingQueries.GetExpiringSafePurchasesAsync(User.GetUserId());
    }

    [HttpGet("{tourId:guid}")]
    public async Task<ActionResult<SafePurchaseDto>> GetSafePurchase(Guid tourId)
    {
        return await _purchasingQueries.GetSafePurchaseAsync(User.GetUserId(), tourId);
    }

    [HttpPost("{tourId:guid}")]
    public async Task<ActionResult> BuyTourSafely(Guid tourId)
    {
        await _purchasingService.BuyTourSafelyAsync(User.GetUserId(), tourId);
        return NoContent();
    }

    [HttpPost("{tourId:guid}/abandonment")]
    public async Task<ActionResult> AbandonSafePurchase(Guid tourId)
    {
        await _purchasingService.AbandonSafePurchaseAsync(User.GetUserId(), tourId);
        return NoContent();
    }
}
