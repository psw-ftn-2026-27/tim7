using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.PromotionSuggesting;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/promotions")]
[Authorize(Roles = "explorer")]
public sealed class PromotionSuggestingController : ControllerBase
{
    private readonly PromotionSuggestingService _suggestingService;
    private readonly PromotionSuggestingQueries _suggestingQueries;

    public PromotionSuggestingController(PromotionSuggestingService suggestingService, PromotionSuggestingQueries suggestingQueries)
    {
        _suggestingService = suggestingService;
        _suggestingQueries = suggestingQueries;
    }

    [HttpGet("suggestion")]
    public async Task<ActionResult<PromotionSuggestionDto>> GetPromotionSuggestion(DateOnly from, DateOnly to)
    {
        return await _suggestingQueries.GetPromotionSuggestionAsync(User.GetUserId(), from, to);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> AcceptPromotion(AcceptPromotionDto dto)
    {
        return await _suggestingService.AcceptPromotionAsync(User.GetUserId(), dto.ProductIds);
    }
}
