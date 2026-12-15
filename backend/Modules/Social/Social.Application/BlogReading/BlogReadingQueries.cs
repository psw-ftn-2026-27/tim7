using Identity.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;
using Social.Application.Blogs;
using Social.Application.Clubs;
using Social.Domain.Blogs;

namespace Social.Application.BlogReading;

public sealed class BlogReadingQueries
{
    private readonly IBlogReadRepository _blogReadRepository;
    private readonly IClubReadRepository _clubReadRepository;
    private readonly IIdentityApi _identityApi;

    public BlogReadingQueries(IBlogReadRepository blogReadRepository, IClubReadRepository clubReadRepository, IIdentityApi identityApi)
    {
        _blogReadRepository = blogReadRepository;
        _clubReadRepository = clubReadRepository;
        _identityApi = identityApi;
    }

    public async Task<BlogDto> GetByIdAsync(Guid id, Guid readerId)
    {
        var blog = await _blogReadRepository.GetByIdAsync(id, readerId);
        if (blog is null || (blog.Status != BlogStatus.Published && blog.Status != BlogStatus.Archived))
        {
            throw new NotFoundException($"Blog {id} does not exist.");
        }

        var commenterIds = blog.Comments.Select(comment => comment.UserId).Distinct().ToList();
        var commenters = await _identityApi.GetUsersByIdsAsync(commenterIds);
        var comments = blog.Comments
            .Select(comment => comment with
            {
                UserEmail = commenters.FirstOrDefault(user => user.Id == comment.UserId)?.Email
            })
            .ToList();

        return blog with { Comments = comments };
    }

    // Blogs by people the reader follows and by members of the reader's clubs come first and carry their section;
    // locals are not marked here, because no city is chosen.
    public async Task<PageResult<BlogListItemDto>> GetVisibleAsync(BlogFilterDto filter, Guid readerId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var followed = await _identityApi.GetFollowedUsersAsync(readerId);
        var followedIds = followed.Select(user => user.Id).ToHashSet();
        var clubmates = await _clubReadRepository.GetClubmatesAsync(readerId);
        var clubmateIds = clubmates.Select(clubmate => clubmate.UserId).Distinct().ToList();

        var blogs = await _blogReadRepository.GetVisibleAsync(
            filter.Category, followedIds.ToList(), clubmateIds, readerId, page, pageSize);
        var items = blogs.Items
            .Select(blog => ToListItem(blog, readerId, followedIds, clubmates, []))
            .ToList();

        return new PageResult<BlogListItemDto>(items, blogs.TotalCount);
    }

    // The sections depend on the reader's follows and clubs and on the authors' home cities from Identity,
    // so the city's published blogs are sorted and paged here rather than in SQL.
    // The category filter is applied when the blogs are read, before the sections, so their order stays (rule P3).
    public async Task<PageResult<BlogListItemDto>> GetByCityAsync(string city, BlogFilterDto filter, Guid readerId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var listCity = new City(city);
        var blogs = await _blogReadRepository.GetPublishedByCityAsync(listCity, filter.Category, readerId);
        var authorIds = blogs.Select(blog => blog.AuthorId).Distinct().ToList();

        var followed = await _identityApi.GetFollowedUsersAsync(readerId);
        var followedIds = followed.Select(user => user.Id).ToHashSet();
        var authors = await _identityApi.GetUsersByIdsAsync(authorIds);
        var localIds = authors
            .Where(author => author.City is not null && new City(author.City).Equals(listCity))
            .Select(author => author.Id)
            .ToHashSet();
        var sharedClubs = await _clubReadRepository.GetSharedActiveClubsAsync(readerId, authorIds);

        var sorted = blogs
            .Select(blog => ToListItem(blog, readerId, followedIds, sharedClubs, localIds))
            .OrderBy(cityBlog => cityBlog.Section)
            .ThenByDescending(cityBlog => cityBlog.Blog.Score)
            .ThenByDescending(cityBlog => cityBlog.Blog.CreatedAt)
            .ToList();
        var items = sorted
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PageResult<BlogListItemDto>(items, sorted.Count);
    }

    // A blog lands in the first section its author belongs to (rule P10); the reader's own blogs are among the others.
    private static BlogListItemDto ToListItem(
        BlogDto blog, Guid readerId, HashSet<Guid> followedIds, List<SharedClubDto> sharedClubs, HashSet<Guid> localIds)
    {
        if (blog.AuthorId == readerId)
        {
            return new BlogListItemDto(blog, BlogListSection.Other, null);
        }
        if (followedIds.Contains(blog.AuthorId))
        {
            return new BlogListItemDto(blog, BlogListSection.Followed, null);
        }
        var sharedClub = sharedClubs.FirstOrDefault(club => club.UserId == blog.AuthorId);
        if (sharedClub is not null)
        {
            return new BlogListItemDto(blog, BlogListSection.Club, sharedClub.ClubName);
        }
        if (localIds.Contains(blog.AuthorId))
        {
            return new BlogListItemDto(blog, BlogListSection.Local, null);
        }
        return new BlogListItemDto(blog, BlogListSection.Other, null);
    }
}
