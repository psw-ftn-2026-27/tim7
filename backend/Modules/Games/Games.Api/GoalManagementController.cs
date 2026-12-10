using Games.Application.GoalManagement;
using Games.Application.Goals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Games.Api;

[ApiController]
[Route("api/games/goals")]
[Authorize(Roles = "explorer")]
public sealed class GoalManagementController : ControllerBase
{
    private readonly GoalManagementService _goalService;
    private readonly GoalManagementQueries _goalQueries;

    public GoalManagementController(GoalManagementService goalService, GoalManagementQueries goalQueries)
    {
        _goalService = goalService;
        _goalQueries = goalQueries;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateGoalDto dto)
    {
        return await _goalService.CreateAsync(User.GetUserId(), dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, UpdateGoalDto dto)
    {
        await _goalService.UpdateAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _goalService.DeleteAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<List<GoalDto>>> GetActive()
    {
        return await _goalQueries.GetActiveGoalsAsync(User.GetUserId());
    }

    [HttpGet("history")]
    public async Task<ActionResult<PageResult<GoalHistoryItemDto>>> GetHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _goalQueries.GetGoalHistoryAsync(User.GetUserId(), page, pageSize);
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<GoalStatisticsDto>> GetStatistics()
    {
        return await _goalQueries.GetGoalStatisticsAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GoalDto>> GetById(Guid id)
    {
        return await _goalQueries.GetGoalAsync(User.GetUserId(), id);
    }
}
