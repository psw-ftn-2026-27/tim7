using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Discounts;

namespace Payment.Infrastructure.Persistence.Discounts;

internal static class DiscountConfiguration
{
    public static void ConfigureDiscounts(this ModelBuilder modelBuilder)
    {
        ConfigureDiscount(modelBuilder.Entity<Discount>());
    }

    private static void ConfigureDiscount(EntityTypeBuilder<Discount> builder)
    {
        builder.Property(discount => discount.Id).ValueGeneratedNever();
        builder.HasIndex(discount => discount.AuthorId);

        builder.OwnsOne(discount => discount.Period);

        builder.OwnsMany(discount => discount.Products, products =>
        {
            products.ToTable("DiscountedProducts");
            products.WithOwner().HasForeignKey("DiscountId");
            products.Property<int>("Id").ValueGeneratedOnAdd();
            products.HasKey("Id");
            products.Property(product => product.Kind).HasConversion<string>().HasMaxLength(20);
            products.Property(product => product.Name).HasMaxLength(200);
        });
    }
}
