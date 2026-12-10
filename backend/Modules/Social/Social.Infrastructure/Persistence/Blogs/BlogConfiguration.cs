using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Blogs;

namespace Social.Infrastructure.Persistence.Blogs;

internal static class BlogConfiguration
{
    public static void ConfigureBlogs(this ModelBuilder modelBuilder)
    {
        ConfigureBlog(modelBuilder.Entity<Blog>());
        ConfigureComment(modelBuilder.Entity<Comment>());
    }

    private static void ConfigureBlog(EntityTypeBuilder<Blog> builder)
    {
        builder.Property(blog => blog.Title).HasMaxLength(200);
        builder.Property(blog => blog.Status).HasConversion<string>().HasMaxLength(20);
        builder.PrimitiveCollection(blog => blog.Categories)
            .ElementType(category => category.HasConversion<string>());
        builder.OwnsOne(blog => blog.City, city =>
        {
            city.Property(value => value.Name).HasMaxLength(100);
            city.Property(value => value.ComparisonName).HasMaxLength(100);
        });

        builder.HasMany(blog => blog.Comments)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(blog => blog.Comments).AutoInclude();

        builder.OwnsMany(blog => blog.Votes, votes =>
        {
            votes.ToTable("BlogVotes");
            votes.WithOwner().HasForeignKey("BlogId");
            votes.Property(vote => vote.Type).HasConversion<string>().HasMaxLength(20);
        });
    }

    private static void ConfigureComment(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("Comments");
        builder.Property(comment => comment.Id).ValueGeneratedNever();
    }
}
