using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.Blogs;

public sealed class Blog : AggregateRoot
{
    public Guid AuthorId { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public List<string> Images { get; private set; }
    public BlogStatus Status { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }
    // Null when the author gave no city; blogs written before cities existed have none either.
    public City? City { get; private set; }
    // Empty when the author chose no category; blogs written before categories existed have none either.
    public List<BlogCategory> Categories { get; private set; }
    private readonly List<Comment> _comments = [];
    public IReadOnlyList<Comment> Comments => _comments;
    private readonly List<BlogVote> _votes = [];
    public IReadOnlyList<BlogVote> Votes => _votes;

    private Blog()
    {
        Title = null!;
        Description = null!;
        Images = null!;
        Categories = null!;
    }

    public Blog(Guid authorId, string title, string description, List<string>? images, City? city, List<BlogCategory> categories)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("A blog requires a title.");
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A blog requires a description.");
        }
        EnsureNoRepeatedCategory(categories);

        AuthorId = authorId;
        Title = title;
        Description = description;
        CreatedAt = DateTime.UtcNow;
        Images = images ?? [];
        Status = BlogStatus.Draft;
        City = city;
        Categories = categories;
    }

    public void Publish()
    {
        if (Status != BlogStatus.Draft)
        {
            throw new DomainException("Only a draft blog can be published.");
        }

        Status = BlogStatus.Published;
    }

    public void Archive()
    {
        if (Status != BlogStatus.Published)
        {
            throw new DomainException("Only a published blog can be archived.");
        }

        Status = BlogStatus.Archived;
    }

    // keptImages are addresses the blog already has; addedImages are addresses of newly uploaded images.
    // A null city removes the blog's city.
    public void Edit(string title, string description, List<string> keptImages, List<string> addedImages, City? city, List<BlogCategory> categories)
    {
        EnsureEditable();
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("A blog requires a title.");
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A blog requires a description.");
        }
        if (keptImages.Any(image => !Images.Contains(image)))
        {
            throw new DomainException("Only images the blog already has can be kept.");
        }
        EnsureNoRepeatedCategory(categories);

        Title = title;
        Description = description;
        Images = [.. keptImages, .. addedImages];
        City = city;
        Categories = categories;
        LastModifiedAt = DateTime.UtcNow;
    }

    public void AddComment(Guid userId, string text)
    {
        EnsurePublished();

        _comments.Add(new Comment(userId, text));
    }

    public void UpdateComment(Guid commentId, Guid userId, string text, DateTime now)
    {
        EnsurePublished();

        GetOwnComment(commentId, userId).Update(text, now);
    }

    public void DeleteComment(Guid commentId, Guid userId, DateTime now)
    {
        EnsurePublished();

        var comment = GetOwnComment(commentId, userId);
        comment.EnsureWithinEditWindow(now);
        _comments.Remove(comment);
    }

    public void Vote(Guid userId, BlogVoteType type)
    {
        if (Status != BlogStatus.Published)
        {
            throw new DomainException("Votes are allowed only on a published blog.");
        }

        var existing = _votes.FirstOrDefault(vote => vote.UserId == userId);
        if (existing is null)
        {
            _votes.Add(new BlogVote(userId, type));
            return;
        }

        _votes.Remove(existing);
        if (existing.Type != type)
        {
            _votes.Add(new BlogVote(userId, type));
        }
    }

    private void EnsurePublished()
    {
        if (Status != BlogStatus.Published)
        {
            throw new DomainException("Comments are allowed only on a published blog.");
        }
    }

    private void EnsureEditable()
    {
        if (Status != BlogStatus.Draft && Status != BlogStatus.Published)
        {
            throw new DomainException("Only a draft or published blog can be edited.");
        }
    }

    // A blog may have several categories, each at most once (rule P2).
    private static void EnsureNoRepeatedCategory(List<BlogCategory> categories)
    {
        if (categories.Distinct().Count() != categories.Count)
        {
            throw new DomainException("A blog cannot have the same category more than once.");
        }
    }

    private Comment GetOwnComment(Guid commentId, Guid userId)
    {
        var comment = _comments.FirstOrDefault(comment => comment.Id == commentId && comment.UserId == userId);
        if (comment is null)
        {
            throw new NotFoundException($"Comment {commentId} does not exist.");
        }
        return comment;
    }
}
