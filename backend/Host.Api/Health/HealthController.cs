using Microsoft.AspNetCore.Mvc;

namespace Host.Api.Health;

// Open to everyone: the delivery on GitHub and a team member in a browser ask it without signing in.
[ApiController]
[Route("api/platform/health")]
public sealed class HealthController : ControllerBase
{
    private readonly HealthQueries _queries;

    public HealthController(HealthQueries queries)
    {
        _queries = queries;
    }

    [HttpGet]
    [ProducesResponseType<HealthDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<HealthDto>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<HealthDto>> GetHealth()
    {
        var health = await _queries.GetHealthAsync();
        return StatusCode(health.IsHealthy ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable, health);
    }
}
