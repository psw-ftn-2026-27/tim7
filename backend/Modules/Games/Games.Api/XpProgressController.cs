using Games.Application.XpProgress;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Games.Api;

[ApiController]
[Route("api/games/xp")]
[Authorize(Roles = "explorer")]
public sealed class XpProgressController : ControllerBase
{
    private readonly XpProgressQueries _progressQueries;

    public XpProgressController(XpProgressQueries progressQueries)
    {
        _progressQueries = progressQueries;
    }

    [HttpGet]
    public async Task<ActionResult<XpOverviewDto>> GetOverview()
    {
        return await _progressQueries.GetOverviewAsync(User.GetUserId());
    }

    [HttpGet("history")]
    public async Task<ActionResult<PageResult<XpGainDto>>> GetXpHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _progressQueries.GetXpHistoryAsync(User.GetUserId(), page, pageSize);
    }
}
