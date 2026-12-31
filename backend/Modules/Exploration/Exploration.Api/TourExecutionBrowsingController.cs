using Exploration.Application.TourExecutionBrowsing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tour-executions")]
[Authorize(Roles = "explorer")]
public sealed class TourExecutionBrowsingController : ControllerBase
{
    private readonly TourExecutionBrowsingQueries _browsingQueries;

    public TourExecutionBrowsingController(TourExecutionBrowsingQueries browsingQueries)
    {
        _browsingQueries = browsingQueries;
    }

    [HttpGet]
    public async Task<ActionResult<PageResult<TourExecutionSummaryDto>>> GetExecutions([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _browsingQueries.GetExecutionsAsync(User.GetUserId(), page, pageSize);
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<TourExecutionStatisticsDto>> GetExecutionStatistics()
    {
        return await _browsingQueries.GetExecutionStatisticsAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TourExecutionDetailsDto>> GetExecution(Guid id)
    {
        return await _browsingQueries.GetExecutionAsync(id, User.GetUserId());
    }
}
