using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;
using Social.Application.ClubOutingScheduling;
using Social.Application.ClubOutings;

namespace Social.Api;

[ApiController]
[Route("api/social/clubs")]
[Authorize]
public sealed class ClubOutingSchedulingController : ControllerBase
{
    private readonly ClubOutingSchedulingService _schedulingService;
    private readonly ClubOutingSchedulingQueries _schedulingQueries;

    public ClubOutingSchedulingController(
        ClubOutingSchedulingService schedulingService,
        ClubOutingSchedulingQueries schedulingQueries)
    {
        _schedulingService = schedulingService;
        _schedulingQueries = schedulingQueries;
    }

    [HttpGet("{id:guid}/outings")]
    public async Task<ActionResult<PageResult<ClubOutingDto>>> GetByClub(
        Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        return await _schedulingQueries.GetByClubAsync(id, User.GetUserId(), page, pageSize);
    }

    [HttpGet("outings/tours")]
    public async Task<ActionResult<PageResult<PublishedTourDto>>> SearchPublishedTours(
        [FromQuery] string? name = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _schedulingQueries.SearchPublishedToursAsync(name, page, pageSize);
    }

    [HttpPost("{id:guid}/outings")]
    [Authorize(Roles = "explorer")]
    public async Task<ActionResult<Guid>> Schedule(Guid id, ScheduleOutingDto dto)
    {
        return await _schedulingService.ScheduleAsync(id, User.GetUserId(), dto);
    }

    [HttpPost("outings/{outingId:guid}/cancel")]
    [Authorize(Roles = "explorer")]
    public async Task<ActionResult> Cancel(Guid outingId)
    {
        await _schedulingService.CancelAsync(outingId, User.GetUserId());
        return NoContent();
    }
}
