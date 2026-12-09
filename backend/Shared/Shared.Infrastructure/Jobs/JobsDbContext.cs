using Microsoft.EntityFrameworkCore;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Jobs;

internal sealed class JobsDbContext : DbContext
{
    public JobsDbContext(DbContextOptions<JobsDbContext> options) : base(options) { }

    public DbSet<ScheduledJob> ScheduledJobs => Set<ScheduledJob>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("jobs");
        builder.ConfigureScheduledJobs();
    }
}
