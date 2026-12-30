using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Wallets;

namespace Payment.Infrastructure.Persistence.Wallets;

internal static class WalletConfiguration
{
    public static void ConfigureWallets(this ModelBuilder modelBuilder)
    {
        ConfigureWallet(modelBuilder.Entity<Wallet>());
        ConfigureTransaction(modelBuilder.Entity<Transaction>());
    }

    private static void ConfigureWallet(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasIndex(wallet => wallet.UserId).IsUnique();

        builder.HasMany(wallet => wallet.Transactions)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsMany(wallet => wallet.Reservations, reservations =>
        {
            reservations.ToTable("Reservations");
            reservations.WithOwner().HasForeignKey("WalletId");
            reservations.Property<int>("Id").ValueGeneratedOnAdd();
            reservations.HasKey("Id");
        });
    }

    private static void ConfigureTransaction(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.Property(transaction => transaction.Id).ValueGeneratedNever();
        builder.Property(transaction => transaction.Kind).HasConversion<string>().HasMaxLength(20).HasDefaultValue(TransactionKind.Deposit); // existing rows are deposits
    }
}
