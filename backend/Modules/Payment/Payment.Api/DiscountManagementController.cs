using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.DiscountManagement;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/discounts")]
[Authorize(Roles = "explorer")]
public sealed class DiscountManagementController : ControllerBase
{
    private readonly DiscountManagementService _managementService;
    private readonly DiscountManagementQueries _managementQueries;

    public DiscountManagementController(DiscountManagementService managementService, DiscountManagementQueries managementQueries)
    {
        _managementService = managementService;
        _managementQueries = managementQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<DiscountDto>>> GetMyDiscounts()
    {
        return await _managementQueries.GetMyDiscountsAsync(User.GetUserId());
    }

    [HttpGet("products-for-sale")]
    public async Task<ActionResult<List<ProductForSaleDto>>> GetMyProductsForSale()
    {
        return await _managementQueries.GetMyProductsForSaleAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}/statistics")]
    public async Task<ActionResult<DiscountStatisticsDto>> GetDiscountStatistics(Guid id)
    {
        return await _managementQueries.GetDiscountStatisticsAsync(User.GetUserId(), id);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateDiscount(DiscountInputDto dto)
    {
        return await _managementService.CreateDiscountAsync(User.GetUserId(), dto.ProductIds, dto.Percentage, dto.Start, dto.End);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> ChangeDiscount(Guid id, DiscountInputDto dto)
    {
        await _managementService.ChangeDiscountAsync(User.GetUserId(), id, dto.ProductIds, dto.Percentage, dto.Start, dto.End);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteDiscount(Guid id)
    {
        await _managementService.DeleteDiscountAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/early-end")]
    public async Task<ActionResult> EndDiscountEarly(Guid id)
    {
        await _managementService.EndDiscountEarlyAsync(User.GetUserId(), id);
        return NoContent();
    }
}
