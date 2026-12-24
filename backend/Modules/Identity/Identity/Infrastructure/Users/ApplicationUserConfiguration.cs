using Identity.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Users;

internal static class ApplicationUserConfiguration
{
    public static void ConfigureApplicationUsers(this ModelBuilder modelBuilder)
    {
        ConfigureApplicationUser(modelBuilder.Entity<ApplicationUser>());
    }

    // The profile stays optional, because accounts made before users had one have no data.
    private static void ConfigureApplicationUser(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.OwnsOne(user => user.BirthDate);
        builder.OwnsOne(user => user.City);
    }
}
