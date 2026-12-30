using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Social.Application.Blogs;
using Social.Domain.Blogs;

namespace Social.Infrastructure.Persistence.Blogs;

internal sealed class BlogReadRepository : IBlogReadRepository
{
    private readonly SocialDbContext _dbContext;

    public BlogReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<BlogDto?> GetByIdAsync(Guid id, Guid readerId)
    {
        return ProjectToDtos(_dbContext.Blogs.Where(blog => blog.Id == id), readerId).FirstOrDefaultAsync();
    }

    public Task<List<BlogDto>> GetByAuthorAsync(Guid authorId)
    {
        return ProjectToDtos(_dbContext.Blogs.Where(blog => blog.AuthorId == authorId), null).ToListAsync();
    }

    public async Task<PageResult<BlogDto>> GetVisibleAsync(
        BlogCategory? category, List<Guid> followedIds, List<Guid> clubmateIds, Guid readerId, int page, int pageSize)
    {
        var visible = WithCategory(_dbContext.Blogs, category)
            .Where(blog => blog.Status == BlogStatus.Published || blog.Status == BlogStatus.Archived)
            .OrderBy(blog => blog.AuthorId == readerId ? 2
                : followedIds.Contains(blog.AuthorId) ? 0
                : clubmateIds.Contains(blog.AuthorId) ? 1
                : 2)
            .ThenByDescending(blog => blog.CreatedAt);

        var totalCount = await visible.CountAsync();
        var items = await ProjectToDtos(visible, null)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<BlogDto>(items, totalCount);
    }

    public Task<List<BlogDto>> GetPublishedByCityAsync(City city, BlogCategory? category, Guid readerId)
    {
        var comparisonName = city.ComparisonName;
        var published = WithCategory(_dbContext.Blogs, category)
            .Where(blog => blog.Status == BlogStatus.Published)
            .Where(blog => blog.City != null && blog.City.ComparisonName == comparisonName);

        return ProjectToDtos(published, readerId).ToListAsync();
    }

    // Without a category the blogs are not filtered; with one, a blog without that category is left out (rule P4).
    private static IQueryable<Blog> WithCategory(IQueryable<Blog> blogs, BlogCategory? category)
    {
        if (category is null)
        {
            return blogs;
        }
        var wanted = category.Value;
        return blogs.Where(blog => blog.Categories.Contains(wanted));
    }

    // Without a reader, MyVote stays empty; the score is derived from the votes in every projection.
    // The sections are read as the domain's value objects, which EF allows only without tracking.
    private static IQueryable<BlogDto> ProjectToDtos(IQueryable<Blog> blogs, Guid? readerId)
    {
        return blogs
            .AsNoTracking()
            .Select(blog => new BlogDto(
                blog.Id,
                blog.AuthorId,
                blog.Title,
                blog.Description,
                blog.CreatedAt,
                blog.Images,
                blog.Status,
                blog.LastModifiedAt,
                blog.City == null ? null : blog.City.Name,
                blog.Categories,
                blog.Comments
                    .Select(comment => new CommentDto(comment.Id, comment.UserId, comment.Text, comment.CreatedAt, comment.LastModifiedAt, null))
                    .ToList(),
                blog.Votes.Count(vote => vote.Type == BlogVoteType.Upvote)
                    - blog.Votes.Count(vote => vote.Type == BlogVoteType.Downvote),
                blog.Votes
                    .Where(vote => vote.UserId == readerId)
                    .Select(vote => (BlogVoteType?)vote.Type)
                    .FirstOrDefault(),
                blog.TourId,
                ToSectionDtos(blog.Sections)));
    }

    // Runs after the query: a Select over the sections inside it becomes a join that loses the order of the tour.
    // Blogs written before tour blogs existed have nothing in the column, so EF hands over null for them.
    private static List<BlogSectionDto> ToSectionDtos(IEnumerable<BlogSection>? sections)
    {
        return (sections ?? [])
            .Select(section => new BlogSectionDto(
                section.KeyPointName,
                section.Sentence,
                section.Images,
                section.Location is null ? null : new KeyPointLocationDto(section.Location.Latitude, section.Location.Longitude)))
            .ToList();
    }
}
