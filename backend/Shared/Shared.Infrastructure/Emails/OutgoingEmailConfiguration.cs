using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Domain.Emails;

namespace Shared.Infrastructure.Emails;

internal static class OutgoingEmailConfiguration
{
    public static void ConfigureOutgoingEmails(this ModelBuilder modelBuilder)
    {
        ConfigureOutgoingEmail(modelBuilder.Entity<OutgoingEmail>());
    }

    private static void ConfigureOutgoingEmail(EntityTypeBuilder<OutgoingEmail> builder)
    {
        builder.Property(email => email.Recipient).HasMaxLength(320);
        builder.Property(email => email.Status).HasConversion<string>().HasMaxLength(20);
    }
}
