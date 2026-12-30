using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.PreparedTourBlogs;

namespace Social.Infrastructure.Persistence.PreparedTourBlogs;

internal static class PreparedTourBlogConfiguration
{
    public static void ConfigurePreparedTourBlogs(this ModelBuilder modelBuilder)
    {
        ConfigurePreparedTourBlog(modelBuilder.Entity<PreparedTourBlog>());
        ConfigureTourBlogSection(modelBuilder.Entity<TourBlogSection>());
    }

    private static void ConfigurePreparedTourBlog(EntityTypeBuilder<PreparedTourBlog> builder)
    {
        builder.Property(blog => blog.Title).HasMaxLength(200);
        builder.Property(blog => blog.Status).HasConversion<string>().HasMaxLength(20);
        // The aggregate cannot see other prepared blogs, so the database keeps at most one per tour execution (P2).
        builder.HasIndex(blog => blog.TourExecutionId).IsUnique();

        builder.HasMany(blog => blog.Sections)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(blog => blog.Sections).AutoInclude();
    }

    private static void ConfigureTourBlogSection(EntityTypeBuilder<TourBlogSection> builder)
    {
        builder.ToTable("PreparedTourBlogSections");
        builder.Property(section => section.Id).ValueGeneratedNever();
        builder.Property(section => section.KeyPointName).HasMaxLength(200);
        builder.OwnsOne(section => section.Location);
        builder.Navigation(section => section.Location).IsRequired();
    }
}
