using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.TopUpRequesting;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/top-up-requests")]
[Authorize(Roles = "explorer")]
public sealed class TopUpRequestingController : ControllerBase
{
    private readonly TopUpRequestingService _requestingService;
    private readonly TopUpRequestingQueries _requestingQueries;

    public TopUpRequestingController(TopUpRequestingService requestingService, TopUpRequestingQueries requestingQueries)
    {
        _requestingService = requestingService;
        _requestingQueries = requestingQueries;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> RequestTopUp(RequestTopUpDto dto)
    {
        return await _requestingService.RequestTopUpAsync(User.GetUserId(), dto.Amount, dto.TourId);
    }

    [HttpPost("{id:guid}/withdrawal")]
    public async Task<ActionResult> WithdrawRequest(Guid id)
    {
        await _requestingService.WithdrawRequestAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<TopUpRequestDto>>> GetMyRequests()
    {
        return await _requestingQueries.GetMyRequestsAsync(User.GetUserId());
    }
}
