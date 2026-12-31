namespace Social.Application.Blogs;

// Location is null for a key point that is not public in the tour's offer.
public sealed record BlogSectionDto(string KeyPointName, string? Sentence, List<string> Images, KeyPointLocationDto? Location);
