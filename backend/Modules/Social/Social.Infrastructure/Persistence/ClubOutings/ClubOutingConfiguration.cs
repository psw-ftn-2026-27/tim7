using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.ClubOutings;

namespace Social.Infrastructure.Persistence.ClubOutings;

internal static class ClubOutingConfiguration
{
    public static void ConfigureClubOutings(this ModelBuilder modelBuilder)
    {
        ConfigureClubOuting(modelBuilder.Entity<ClubOuting>());
    }

    private static void ConfigureClubOuting(EntityTypeBuilder<ClubOuting> builder)
    {
        builder.ToTable("ClubOutings");
        builder.Property(outing => outing.Status).HasConversion<string>().HasMaxLength(20);
    }
}
