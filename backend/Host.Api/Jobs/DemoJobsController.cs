using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Infrastructure.Jobs;

namespace Host.Api.Jobs;

// Development only: shows the background jobs through Scalar and the server log.
// Internal, so MVC does not find it by itself; AddDemoJobsController adds it in development.
[ApiController]
[Route("api/platform/jobs/demo")]
[Authorize(Roles = "administrator")]
internal sealed class DemoJobsController : ControllerBase
{
    private readonly JobScheduler _scheduler;

    public DemoJobsController(JobScheduler scheduler)
    {
        _scheduler = scheduler;
    }

    // runAt is UTC, e.g. 2026-12-08T10:00:00Z.
    [HttpPost("{subjectId}")]
    public async Task<ActionResult> Schedule(string subjectId, [FromQuery] DateTime runAt)
    {
        await _scheduler.ScheduleAsync(DemoJobHandler.JobKind, subjectId, runAt);
        return NoContent();
    }

    [HttpPost("{subjectId}/failing")]
    public async Task<ActionResult> ScheduleFailing(string subjectId, [FromQuery] DateTime runAt)
    {
        await _scheduler.ScheduleAsync(FailingDemoJobHandler.JobKind, subjectId, runAt);
        return NoContent();
    }

    [HttpDelete("{subjectId}")]
    public async Task<ActionResult> Cancel(string subjectId)
    {
        await _scheduler.CancelAsync(DemoJobHandler.JobKind, subjectId);
        return NoContent();
    }
}
