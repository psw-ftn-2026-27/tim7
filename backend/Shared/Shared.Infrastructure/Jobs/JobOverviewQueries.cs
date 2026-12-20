using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Jobs;

// The administrator's overview of the one-off jobs. Reads by projection and never changes a job.
public sealed class JobOverviewQueries
{
    private static readonly TimeSpan SucceededJobsShownFor = TimeSpan.FromDays(7);

    private readonly JobsDbContext _context;

    internal JobOverviewQueries(JobsDbContext context)
    {
        _context = context;
    }

    // Waiting jobs come in the order they run; succeeded and failed ones newest first.
    public async Task<PageResult<JobListItemDto>> GetJobsAsync(JobGroup group, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var jobs = _context.ScheduledJobs.AsNoTracking();
        var succeededSince = DateTime.UtcNow - SucceededJobsShownFor;
        var jobsOfGroup = group switch
        {
            JobGroup.Waiting => jobs
                .Where(job => job.Status == JobStatus.Waiting)
                .OrderBy(job => job.RunAt),
            JobGroup.Succeeded => jobs
                .Where(job => job.Status == JobStatus.Succeeded && job.FinishedAt >= succeededSince)
                .OrderByDescending(job => job.FinishedAt),
            _ => jobs
                .Where(job => job.Status == JobStatus.Failed)
                .OrderByDescending(job => job.FinishedAt)
        };

        var totalCount = await jobsOfGroup.CountAsync();
        var items = await jobsOfGroup
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            // A job that finished before FinishedAt existed shows its RunAt instead.
            .Select(job => new JobListItemDto(
                job.Id,
                job.Key.Kind,
                job.Key.SubjectId,
                job.Status == JobStatus.Waiting ? job.RunAt : job.FinishedAt ?? job.RunAt,
                job.Attempts.Count()))
            .ToListAsync();

        return new PageResult<JobListItemDto>(items, totalCount);
    }

    public async Task<JobDetailsDto> GetJobAsync(Guid jobId)
    {
        var details = await _context.ScheduledJobs
            .AsNoTracking()
            .Where(job => job.Id == jobId)
            .Select(job => new JobDetailsDto(
                job.Id,
                job.Key.Kind,
                job.Key.SubjectId,
                job.Status == JobStatus.Waiting ? job.RunAt : job.FinishedAt ?? job.RunAt,
                job.Attempts.Count(),
                job.Attempts
                    .OrderBy(attempt => attempt.At)
                    .Select(attempt => new JobAttemptDto(attempt.At, attempt.Error))
                    .ToList()))
            .SingleOrDefaultAsync();
        if (details is null)
        {
            throw new NotFoundException($"Job {jobId} does not exist.");
        }
        return details;
    }
}
