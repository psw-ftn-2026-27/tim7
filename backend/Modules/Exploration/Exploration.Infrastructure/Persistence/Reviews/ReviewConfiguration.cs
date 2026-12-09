using Exploration.Domain.Reviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.Reviews;

internal static class ReviewConfiguration
{
    public static void ConfigureReviews(this ModelBuilder modelBuilder)
    {
        ConfigureReview(modelBuilder.Entity<Review>());
    }

    private static void ConfigureReview(EntityTypeBuilder<Review> builder)
    {
        // A tourist has at most one review of a tour; the index guards it against two simultaneous writes.
        builder.HasIndex(review => new { review.TouristId, review.TourId }).IsUnique();

        builder.OwnsOne(review => review.Rating);
        builder.Navigation(review => review.Rating).IsRequired();
    }
}
