using Exploration.Application.LocationSearchAnalytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/location-searches")]
[Authorize(Roles = "explorer")]
public sealed class LocationSearchAnalyticsController : ControllerBase
{
    private readonly LocationSearchAnalyticsQueries _analyticsQueries;

    public LocationSearchAnalyticsController(LocationSearchAnalyticsQueries analyticsQueries)
    {
        _analyticsQueries = analyticsQueries;
    }

    [HttpGet("zones")]
    public async Task<ActionResult<QueryZonesOverviewDto>> GetOverview(
        [FromQuery] double south, [FromQuery] double west, [FromQuery] double north, [FromQuery] double east,
        [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        return await _analyticsQueries.GetOverviewAsync(south, west, north, east, from, to);
    }

    [HttpGet("zones/{row:int}/{column:int}")]
    public async Task<ActionResult<ZoneDetailsDto>> GetZoneDetails(int row, int column, [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        return await _analyticsQueries.GetZoneDetailsAsync(row, column, from, to);
    }
}
