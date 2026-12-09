using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Domain;
using Shared.Infrastructure.Jobs;

namespace Host.Api.Jobs;

// The administrator's overview of the one-off jobs. Public, so it exists in every environment, unlike the demo.
[ApiController]
[Route("api/platform/jobs")]
[Authorize(Roles = "administrator")]
public sealed class JobAdministrationController : ControllerBase
{
    private readonly JobOverviewQueries _overviewQueries;
    private readonly JobAdministrationService _administrationService;

    public JobAdministrationController(JobOverviewQueries overviewQueries, JobAdministrationService administrationService)
    {
        _overviewQueries = overviewQueries;
        _administrationService = administrationService;
    }

    [HttpGet]
    public async Task<ActionResult<PageResult<JobListItemDto>>> GetJobs(
        [FromQuery] JobGroup group = JobGroup.Waiting, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _overviewQueries.GetJobsAsync(group, page, pageSize);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<JobDetailsDto>> GetJob(Guid id)
    {
        return await _overviewQueries.GetJobAsync(id);
    }

    [HttpPost("{id:guid}/retry")]
    public async Task<ActionResult> Retry(Guid id)
    {
        await _administrationService.RetryAsync(id);
        return NoContent();
    }
}
