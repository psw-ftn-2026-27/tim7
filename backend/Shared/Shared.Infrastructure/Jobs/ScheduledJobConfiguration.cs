using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Jobs;

internal static class ScheduledJobConfiguration
{
    public static void ConfigureScheduledJobs(this ModelBuilder modelBuilder)
    {
        ConfigureScheduledJob(modelBuilder.Entity<ScheduledJob>());
    }

    private static void ConfigureScheduledJob(EntityTypeBuilder<ScheduledJob> builder)
    {
        builder.Property(job => job.Status).HasConversion<string>().HasMaxLength(20);

        // One key has at most one waiting job; the index guards it against two simultaneous schedules.
        builder.OwnsOne(job => job.Key, key =>
        {
            key.Property(k => k.Kind).HasMaxLength(100);
            key.Property(k => k.SubjectId).HasMaxLength(100);
            key.HasIndex(k => new { k.Kind, k.SubjectId })
                .IsUnique()
                .HasFilter("\"Status\" = 'Waiting'");
        });
        builder.Navigation(job => job.Key).IsRequired();

        builder.OwnsMany(job => job.Attempts, attempts =>
        {
            attempts.ToTable("ScheduledJobAttempts");
            attempts.WithOwner().HasForeignKey("ScheduledJobId");
        });
    }
}
