using Games.Domain.Goals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.Goals;

internal static class GoalConfiguration
{
    public static void ConfigureGoals(this ModelBuilder modelBuilder)
    {
        ConfigureGoal(modelBuilder.Entity<Goal>());
    }

    private static void ConfigureGoal(EntityTypeBuilder<Goal> builder)
    {
        builder.ToTable("Goals");
        builder.Property(goal => goal.Id).ValueGeneratedNever();
        builder.Property(goal => goal.Status).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(goal => goal.Type, type =>
        {
            type.Property(goalType => goalType.Kind).HasConversion<string>().HasMaxLength(20);
            type.Property(goalType => goalType.ChallengeKind).HasConversion<string>().HasMaxLength(20);
        });
        builder.Navigation(goal => goal.Type).IsRequired();

        builder.HasIndex(goal => new { goal.UserId, goal.Status });
    }
}
