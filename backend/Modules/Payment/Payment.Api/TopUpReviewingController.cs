using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.TopUpReviewing;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/top-up-requests")]
[Authorize(Roles = "administrator")]
public sealed class TopUpReviewingController : ControllerBase
{
    private readonly TopUpReviewingService _reviewingService;
    private readonly TopUpReviewingQueries _reviewingQueries;

    public TopUpReviewingController(TopUpReviewingService reviewingService, TopUpReviewingQueries reviewingQueries)
    {
        _reviewingService = reviewingService;
        _reviewingQueries = reviewingQueries;
    }

    [HttpGet("pending")]
    public async Task<ActionResult<List<PendingTopUpRequestDto>>> GetPendingRequests()
    {
        return await _reviewingQueries.GetPendingRequestsAsync();
    }

    [HttpPost("{id:guid}/approval")]
    public async Task<ActionResult> ApproveRequest(Guid id)
    {
        await _reviewingService.ApproveRequestAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/rejection")]
    public async Task<ActionResult> RejectRequest(Guid id, RejectRequestDto dto)
    {
        await _reviewingService.RejectRequestAsync(User.GetUserId(), id, dto.Reason);
        return NoContent();
    }
}
