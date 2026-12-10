using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.ClubOutingCalendar;
using Social.Application.ClubOutings;

namespace Social.Api;

[ApiController]
[Route("api/social/clubs")]
[Authorize]
public sealed class ClubOutingCalendarController : ControllerBase
{
    private readonly ClubOutingCalendarQueries _calendarQueries;

    public ClubOutingCalendarController(ClubOutingCalendarQueries calendarQueries)
    {
        _calendarQueries = calendarQueries;
    }

    // from and to are UTC instants, e.g. 2026-11-30T23:00:00Z, the start of the month and of the next one.
    [HttpGet("{id:guid}/outings/calendar")]
    public async Task<ActionResult<List<ClubOutingDto>>> GetMonth(
        Guid id, [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        return await _calendarQueries.GetMonthAsync(id, User.GetUserId(), from, to);
    }
}
