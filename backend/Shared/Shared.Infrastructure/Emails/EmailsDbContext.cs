using Microsoft.EntityFrameworkCore;
using Shared.Domain.Emails;

namespace Shared.Infrastructure.Emails;

internal sealed class EmailsDbContext : DbContext
{
    public EmailsDbContext(DbContextOptions<EmailsDbContext> options) : base(options) { }

    public DbSet<OutgoingEmail> OutgoingEmails => Set<OutgoingEmail>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("emails");
        builder.ConfigureOutgoingEmails();
    }
}
