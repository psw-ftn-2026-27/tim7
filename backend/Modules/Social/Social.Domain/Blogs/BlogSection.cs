namespace Social.Domain.Blogs;

// One key point in a published tour blog. A value object, because sections never change after publishing.
public sealed record BlogSection
{
    public string KeyPointName { get; private init; } = null!;
    // Null when the explorer wrote nothing about the key point.
    public string? Sentence { get; private init; }
    public List<string> Images { get; private init; } = null!;
    // Null for a key point that is not public in the tour's offer.
    public KeyPointLocation? Location { get; private init; }

    private BlogSection() { }

    public BlogSection(string keyPointName, string? sentence, List<string> images, KeyPointLocation? location)
    {
        KeyPointName = keyPointName;
        Sentence = sentence;
        Images = images;
        Location = location;
    }
}
