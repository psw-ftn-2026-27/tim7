using Social.Application.Blogs;

namespace Social.Application.TourBlogPreparation;

// Only the explorer who walked the tour reads this, so the location is given for every key point, public or not.
public sealed record TourBlogSectionDto(
    Guid KeyPointId,
    string KeyPointName,
    KeyPointLocationDto Location,
    string? Sentence,
    List<string> Images);
