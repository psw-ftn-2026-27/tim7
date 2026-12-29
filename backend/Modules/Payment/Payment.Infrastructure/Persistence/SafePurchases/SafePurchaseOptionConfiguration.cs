using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.SafePurchases;

namespace Payment.Infrastructure.Persistence.SafePurchases;

internal static class SafePurchaseOptionConfiguration
{
    public static void ConfigureSafePurchaseOptions(this ModelBuilder modelBuilder)
    {
        ConfigureSafePurchaseOption(modelBuilder.Entity<SafePurchaseOption>());
    }

    private static void ConfigureSafePurchaseOption(EntityTypeBuilder<SafePurchaseOption> builder)
    {
        builder.Property(option => option.Id).ValueGeneratedNever();
        builder.HasIndex(option => option.TourId).IsUnique();
        builder.HasIndex(option => option.AuthorId);
    }
}
