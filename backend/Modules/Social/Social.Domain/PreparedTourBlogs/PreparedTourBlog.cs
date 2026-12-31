using Shared.Domain;
using Shared.Domain.Exceptions;
using Social.Domain.Blogs;

namespace Social.Domain.PreparedTourBlogs;

// A blog that waits for the explorer after a completed tour. It stays stored after publishing,
// so the same tour execution never gets another one (P2).
public sealed class PreparedTourBlog : AggregateRoot
{
    public Guid AuthorId { get; private set; }
    public Guid TourExecutionId { get; private set; }
    public Guid TourId { get; private set; }
    public string Title { get; private set; }
    public PreparedTourBlogStatus Status { get; private set; }
    // Uploaded images that are on no key point yet, in the order they were added.
    public List<string> UnassignedImages { get; private set; }
    private readonly List<TourBlogSection> _sections = [];
    public IReadOnlyList<TourBlogSection> Sections => _sections.OrderBy(section => section.Order).ToList();

    private PreparedTourBlog()
    {
        Title = null!;
        UnassignedImages = null!;
    }

    // One section per visited key point. Sections are never added later, so a key point
    // that was not visited cannot enter the blog (P3).
    public PreparedTourBlog(Guid authorId, Guid tourExecutionId, Guid tourId, string tourName, List<TourBlogSection> sections)
        : base(Guid.NewGuid())
    {
        EnsureHasTitle(tourName);

        AuthorId = authorId;
        TourExecutionId = tourExecutionId;
        TourId = tourId;
        Title = tourName;
        Status = PreparedTourBlogStatus.Waiting;
        UnassignedImages = [];
        _sections.AddRange(sections);
    }

    public void Rename(string title)
    {
        EnsureWaiting();
        EnsureHasTitle(title);

        Title = title;
    }

    public void AddImages(List<string> addresses)
    {
        EnsureWaiting();

        UnassignedImages.AddRange(addresses);
    }

    // Moves an image from wherever it is now. The position is counted from zero among the images
    // the section has without the moved one.
    public void PlaceImage(string address, Guid keyPointId, int position)
    {
        EnsureWaiting();
        EnsureHasImage(address);
        var section = GetSection(keyPointId);
        if (position < 0 || position > section.Images.Count(image => image != address))
        {
            throw new DomainException("The position of an image must be within its section.");
        }

        TakeOutImage(address);
        section.PlaceImage(address, position);
    }

    public void UnplaceImage(string address)
    {
        EnsureWaiting();
        EnsureHasImage(address);

        TakeOutImage(address);
        UnassignedImages.Add(address);
    }

    // A blank sentence removes the existing one (P5).
    public void WriteSentence(Guid keyPointId, string? sentence)
    {
        EnsureWaiting();

        GetSection(keyPointId).WriteSentence(sentence);
    }

    public void RemoveSection(Guid keyPointId)
    {
        EnsureWaiting();

        _sections.Remove(GetSection(keyPointId));
    }

    // Returns the published blog; images that are on no key point do not enter it.
    public Blog Publish()
    {
        EnsureWaiting();
        if (!_sections.Any(section => section.HasContent()))
        {
            throw new DomainException("A tour blog can be published only with at least one image on a key point or at least one sentence.");
        }

        Status = PreparedTourBlogStatus.Published;

        return new Blog(AuthorId, Title, TourId, Sections.Select(section => section.ToBlogSection()).ToList());
    }

    private void TakeOutImage(string address)
    {
        UnassignedImages.Remove(address);
        foreach (var section in _sections)
        {
            section.RemoveImage(address);
        }
    }

    private TourBlogSection GetSection(Guid keyPointId)
    {
        return _sections.FirstOrDefault(section => section.KeyPointId == keyPointId)
            ?? throw new DomainException("The key point is not in the blog.");
    }

    private void EnsureHasImage(string address)
    {
        if (!UnassignedImages.Contains(address) && !_sections.Any(section => section.Images.Contains(address)))
        {
            throw new DomainException("Only an image the blog already has can be moved.");
        }
    }

    private void EnsureWaiting()
    {
        if (Status != PreparedTourBlogStatus.Waiting)
        {
            throw new DomainException("A prepared blog cannot change after it is published.");
        }
    }

    private static void EnsureHasTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("A blog requires a title.");
        }
    }
}
