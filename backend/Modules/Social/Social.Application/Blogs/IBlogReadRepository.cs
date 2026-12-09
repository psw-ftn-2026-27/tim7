using Shared.Domain;
using Social.Domain.Blogs;

namespace Social.Application.Blogs;

public interface IBlogReadRepository
{
    Task<BlogDto?> GetByIdAsync(Guid id, Guid readerId);
    Task<List<BlogDto>> GetByAuthorAsync(Guid authorId);
    Task<PageResult<BlogDto>> GetVisibleAsync(BlogCategory? category, int page, int pageSize);
    Task<List<BlogDto>> GetPublishedByCityAsync(City city, BlogCategory? category, Guid readerId);
}
