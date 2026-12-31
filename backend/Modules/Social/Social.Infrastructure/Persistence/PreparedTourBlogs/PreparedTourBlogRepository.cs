using Microsoft.EntityFrameworkCore;
using Social.Application.PreparedTourBlogs;
using Social.Domain.PreparedTourBlogs;

namespace Social.Infrastructure.Persistence.PreparedTourBlogs;

internal sealed class PreparedTourBlogRepository : IPreparedTourBlogRepository
{
    private readonly SocialDbContext _dbContext;

    public PreparedTourBlogRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PreparedTourBlog?> GetByTourExecutionAsync(Guid tourExecutionId)
    {
        return _dbContext.PreparedTourBlogs.FirstOrDefaultAsync(blog => blog.TourExecutionId == tourExecutionId);
    }

    public void Add(PreparedTourBlog blog)
    {
        _dbContext.PreparedTourBlogs.Add(blog);
    }
}
