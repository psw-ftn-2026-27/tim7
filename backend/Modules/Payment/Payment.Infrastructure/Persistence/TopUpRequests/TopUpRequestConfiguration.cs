using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.TopUpRequests;

namespace Payment.Infrastructure.Persistence.TopUpRequests;

internal static class TopUpRequestConfiguration
{
    public static void ConfigureTopUpRequests(this ModelBuilder modelBuilder)
    {
        ConfigureTopUpRequest(modelBuilder.Entity<TopUpRequest>());
    }

    private static void ConfigureTopUpRequest(EntityTypeBuilder<TopUpRequest> builder)
    {
        builder.Property(request => request.Id).ValueGeneratedNever();
        builder.HasIndex(request => request.UserId);
        builder.Property(request => request.Status).HasConversion<string>().HasMaxLength(20);

        // A request sent from the wallet has no tour, so the tour columns allow null.
        builder.OwnsOne(request => request.RequestedTour, tour =>
        {
            tour.Property(requestedTour => requestedTour.Name).HasMaxLength(200);
        });

        // A pending request has no decision, so the decision columns allow null.
        builder.OwnsOne(request => request.Decision);
    }
}
