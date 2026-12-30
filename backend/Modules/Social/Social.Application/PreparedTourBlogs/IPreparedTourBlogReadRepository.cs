using Social.Application.TourBlogPreparation;

namespace Social.Application.PreparedTourBlogs;

public interface IPreparedTourBlogReadRepository
{
    Task<PreparedTourBlogDto?> GetByTourExecutionAsync(Guid tourExecutionId);
    Task<List<Guid>> GetPublishedTourExecutionIdsAsync(Guid authorId);
}
