using Microsoft.EntityFrameworkCore;
using Social.Application.Blogs;
using Social.Application.PreparedTourBlogs;
using Social.Application.TourBlogPreparation;
using Social.Domain.PreparedTourBlogs;

namespace Social.Infrastructure.Persistence.PreparedTourBlogs;

internal sealed class PreparedTourBlogReadRepository : IPreparedTourBlogReadRepository
{
    private readonly SocialDbContext _dbContext;

    public PreparedTourBlogReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PreparedTourBlogDto?> GetByTourExecutionAsync(Guid tourExecutionId)
    {
        return _dbContext.PreparedTourBlogs
            .Where(blog => blog.TourExecutionId == tourExecutionId)
            .Select(blog => new PreparedTourBlogDto(
                blog.TourExecutionId,
                blog.TourId,
                blog.AuthorId,
                blog.Title,
                blog.Status,
                blog.UnassignedImages,
                blog.Sections
                    .OrderBy(section => section.Order)
                    .Select(section => new TourBlogSectionDto(
                        section.KeyPointId,
                        section.KeyPointName,
                        new KeyPointLocationDto(section.Location.Latitude, section.Location.Longitude),
                        section.Sentence,
                        section.Images))
                    .ToList()))
            .FirstOrDefaultAsync();
    }

    public Task<List<Guid>> GetPublishedTourExecutionIdsAsync(Guid authorId)
    {
        return _dbContext.PreparedTourBlogs
            .Where(blog => blog.AuthorId == authorId && blog.Status == PreparedTourBlogStatus.Published)
            .Select(blog => blog.TourExecutionId)
            .ToListAsync();
    }
}
