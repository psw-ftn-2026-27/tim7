using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.SafePurchaseManagement;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/safe-purchase-tours")]
[Authorize(Roles = "explorer")]
public sealed class SafePurchaseManagementController : ControllerBase
{
    private readonly SafePurchaseManagementService _managementService;
    private readonly SafePurchaseManagementQueries _managementQueries;

    public SafePurchaseManagementController(SafePurchaseManagementService managementService, SafePurchaseManagementQueries managementQueries)
    {
        _managementService = managementService;
        _managementQueries = managementQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<SafePurchaseToursDto>> GetMySafePurchaseTours()
    {
        return await _managementQueries.GetMySafePurchaseToursAsync(User.GetUserId());
    }

    [HttpPost("{tourId:guid}/turn-on")]
    public async Task<ActionResult> TurnOnSafePurchase(Guid tourId)
    {
        await _managementService.TurnOnSafePurchaseAsync(User.GetUserId(), tourId);
        return NoContent();
    }

    [HttpPost("{tourId:guid}/turn-off")]
    public async Task<ActionResult> TurnOffSafePurchase(Guid tourId)
    {
        await _managementService.TurnOffSafePurchaseAsync(User.GetUserId(), tourId);
        return NoContent();
    }
}
