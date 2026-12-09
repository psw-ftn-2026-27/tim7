using Social.Application.Blogs;

namespace Social.Application.BlogReading;

// ClubName is the name of one active club the reader and the author share; it is filled only in the Club section.
public sealed record CityBlogDto(BlogDto Blog, CityBlogSection Section, string? ClubName);
