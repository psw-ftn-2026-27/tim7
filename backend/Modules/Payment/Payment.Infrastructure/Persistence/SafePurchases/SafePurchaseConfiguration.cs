using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.SafePurchases;

namespace Payment.Infrastructure.Persistence.SafePurchases;

internal static class SafePurchaseConfiguration
{
    public static void ConfigureSafePurchases(this ModelBuilder modelBuilder)
    {
        ConfigureSafePurchase(modelBuilder.Entity<SafePurchase>());
    }

    private static void ConfigureSafePurchase(EntityTypeBuilder<SafePurchase> builder)
    {
        builder.Property(purchase => purchase.Id).ValueGeneratedNever();
        builder.Property(purchase => purchase.Outcome).HasConversion<string>().HasMaxLength(20);
        // A buyer uses safe purchase for a tour only once.
        builder.HasIndex(purchase => new { purchase.BuyerId, purchase.TourId }).IsUnique();
    }
}
