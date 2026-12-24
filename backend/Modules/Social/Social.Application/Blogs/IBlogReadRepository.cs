using Shared.Domain;
using Social.Domain.Blogs;

namespace Social.Application.Blogs;

public interface IBlogReadRepository
{
    Task<BlogDto?> GetByIdAsync(Guid id, Guid readerId);
    Task<List<BlogDto>> GetByAuthorAsync(Guid authorId);
    // Blogs by followed authors come first, then blogs by clubmates, then the rest; each part newest first.
    Task<PageResult<BlogDto>> GetVisibleAsync(
        BlogCategory? category, List<Guid> followedIds, List<Guid> clubmateIds, Guid readerId, int page, int pageSize);
    Task<List<BlogDto>> GetPublishedByCityAsync(City city, BlogCategory? category, Guid readerId);
}
