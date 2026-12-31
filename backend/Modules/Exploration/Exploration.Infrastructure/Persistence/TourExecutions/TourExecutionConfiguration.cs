using Exploration.Domain.TourExecutions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.TourExecutions;

internal static class TourExecutionConfiguration
{
    public static void ConfigureTourExecutions(this ModelBuilder modelBuilder)
    {
        ConfigureTourExecution(modelBuilder.Entity<TourExecution>());
    }

    private static void ConfigureTourExecution(EntityTypeBuilder<TourExecution> builder)
    {
        builder.Property(execution => execution.Status).HasConversion<string>().HasMaxLength(20);

        // A tourist has at most one active session; the index guards it against two simultaneous starts.
        builder.HasIndex(execution => execution.TouristId)
            .IsUnique()
            .HasFilter("\"Status\" = 'Active'");

        builder.OwnsOne(execution => execution.StartLocation);
        builder.Navigation(execution => execution.StartLocation).IsRequired();

        builder.OwnsOne(execution => execution.LastKnownLocation);
        builder.Navigation(execution => execution.LastKnownLocation).IsRequired();

        // A table and not JSON: the discovered secrets query matches completions against the tour's key points.
        builder.OwnsMany(execution => execution.KeyPointCompletions, completions =>
        {
            completions.ToTable("KeyPointCompletions");
            completions.WithOwner().HasForeignKey("TourExecutionId");
        });

        builder.OwnsMany(execution => execution.Periods, periods =>
        {
            periods.ToTable("ExecutionPeriods");
            periods.WithOwner().HasForeignKey("TourExecutionId");
            periods.HasKey(period => period.Id);
            // The ID is generated in the constructor; without this EF would take a new period for an existing row.
            periods.Property(period => period.Id).ValueGeneratedNever();

            // A table and not JSON, so a position check inserts one row instead of rewriting the whole path.
            periods.OwnsMany(period => period.Path, path =>
            {
                path.ToTable("PathPoints");
                path.WithOwner().HasForeignKey("ExecutionPeriodId");
                path.OwnsOne(point => point.Location);
                path.Navigation(point => point.Location).IsRequired();
            });
        });
    }
}
