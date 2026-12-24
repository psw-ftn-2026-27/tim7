using Games.Domain.Xp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.Xp;

internal static class XpAccountConfiguration
{
    public static void ConfigureXpAccounts(this ModelBuilder modelBuilder)
    {
        ConfigureXpAccount(modelBuilder.Entity<XpAccount>());
    }

    private static void ConfigureXpAccount(EntityTypeBuilder<XpAccount> builder)
    {
        builder.ToTable("XpAccounts");
        builder.Property(account => account.Id).ValueGeneratedNever();

        builder.OwnsMany(account => account.Gains, gains =>
        {
            gains.ToTable("XpGains");
            gains.WithOwner().HasForeignKey("XpAccountId");
            gains.Property(gain => gain.Source).HasConversion<string>().HasMaxLength(20);
        });

        builder.OwnsMany(account => account.EarnedTitles, titles =>
        {
            titles.ToTable("EarnedTitles");
            titles.WithOwner().HasForeignKey("XpAccountId");
            titles.Property(earned => earned.Title).HasConversion<string>().HasMaxLength(20);
        });

        builder.HasIndex(account => account.UserId).IsUnique();
    }
}
