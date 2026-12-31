using Social.Domain.PreparedTourBlogs;

namespace Social.Application.PreparedTourBlogs;

public interface IPreparedTourBlogRepository
{
    Task<PreparedTourBlog?> GetByTourExecutionAsync(Guid tourExecutionId);
    void Add(PreparedTourBlog blog);
}
