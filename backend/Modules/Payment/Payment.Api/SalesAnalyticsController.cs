using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.SalesAnalytics;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/sales-analytics")]
[Authorize(Roles = "explorer")]
public sealed class SalesAnalyticsController : ControllerBase
{
    private readonly SalesAnalyticsQueries _analyticsQueries;

    public SalesAnalyticsController(SalesAnalyticsQueries analyticsQueries)
    {
        _analyticsQueries = analyticsQueries;
    }

    [HttpGet("products")]
    public async Task<ActionResult<List<AuthorProductDto>>> GetMyProducts()
    {
        return await _analyticsQueries.GetMyProductsAsync(User.GetUserId());
    }

    [HttpGet]
    public async Task<ActionResult<SalesAnalyticsDto>> GetSalesAnalytics(DateOnly from, DateOnly to, Guid? productId)
    {
        return await _analyticsQueries.GetSalesAnalyticsAsync(User.GetUserId(), from, to, productId);
    }
}
