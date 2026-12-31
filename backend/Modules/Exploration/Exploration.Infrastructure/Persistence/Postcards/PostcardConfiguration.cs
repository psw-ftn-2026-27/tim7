using Exploration.Domain.Postcards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.Postcards;

internal static class PostcardConfiguration
{
    public static void ConfigurePostcards(this ModelBuilder modelBuilder)
    {
        ConfigurePostcard(modelBuilder.Entity<Postcard>());
    }

    private static void ConfigurePostcard(EntityTypeBuilder<Postcard> builder)
    {
        builder.Property(postcard => postcard.KeyPointName).HasMaxLength(200);

        builder.OwnsOne(postcard => postcard.Location);
        builder.Navigation(postcard => postcard.Location).IsRequired();

        builder.OwnsOne(postcard => postcard.Excerpt);
        builder.Navigation(postcard => postcard.Excerpt).IsRequired();
    }
}
