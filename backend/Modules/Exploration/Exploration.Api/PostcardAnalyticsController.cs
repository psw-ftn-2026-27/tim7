using Exploration.Application.PostcardAnalytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tours/{tourId:guid}/postcard-statistics")]
[Authorize(Roles = "explorer")]
public sealed class PostcardAnalyticsController : ControllerBase
{
    private readonly PostcardAnalyticsQueries _analyticsQueries;

    public PostcardAnalyticsController(PostcardAnalyticsQueries analyticsQueries)
    {
        _analyticsQueries = analyticsQueries;
    }

    [HttpGet]
    public async Task<ActionResult<PostcardStatisticsDto>> GetPostcardStatistics(Guid tourId, DateOnly from, DateOnly to)
    {
        return await _analyticsQueries.GetPostcardStatisticsAsync(tourId, User.GetUserId(), from, to);
    }
}
