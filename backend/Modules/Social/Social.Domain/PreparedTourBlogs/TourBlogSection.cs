using Shared.Domain;
using Social.Domain.Blogs;

namespace Social.Domain.PreparedTourBlogs;

// One visited key point in a prepared tour blog. The key point's data is copied, so a later change of the tour does not change the blog.
public sealed class TourBlogSection : Entity
{
    public Guid KeyPointId { get; private set; }
    public int Order { get; private set; }
    public string KeyPointName { get; private set; }
    public KeyPointLocation Location { get; private set; }
    // Whether the tour's offer shows the key point to everyone.
    public bool IsPublic { get; private set; }
    // Null when the explorer wrote nothing about the key point.
    public string? Sentence { get; private set; }
    public List<string> Images { get; private set; }

    private TourBlogSection()
    {
        KeyPointName = null!;
        Location = null!;
        Images = null!;
    }

    public TourBlogSection(Guid keyPointId, int order, string keyPointName, KeyPointLocation location, bool isPublic)
        : base(Guid.NewGuid())
    {
        KeyPointId = keyPointId;
        Order = order;
        KeyPointName = keyPointName;
        Location = location;
        IsPublic = isPublic;
        Images = [];
    }

    internal bool HasContent()
    {
        return Images.Count > 0 || Sentence is not null;
    }

    internal void WriteSentence(string? sentence)
    {
        Sentence = string.IsNullOrWhiteSpace(sentence) ? null : sentence;
    }

    internal void PlaceImage(string address, int position)
    {
        Images.Insert(position, address);
    }

    internal void RemoveImage(string address)
    {
        Images.Remove(address);
    }

    // Everyone reads a published blog, so the place of a key point that is not public stays behind.
    // The place is copied, because EF stores an owned value under one owner only.
    internal BlogSection ToBlogSection()
    {
        var publicLocation = IsPublic ? new KeyPointLocation(Location.Latitude, Location.Longitude) : null;

        return new BlogSection(KeyPointName, Sentence, [.. Images], publicLocation);
    }
}
