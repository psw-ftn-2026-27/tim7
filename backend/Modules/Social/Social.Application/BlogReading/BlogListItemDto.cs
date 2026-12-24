using Social.Application.Blogs;

namespace Social.Application.BlogReading;

// One blog in the list of all blogs or in a city's list, with the section it is shown in.
// ClubName is the name of one active club the reader and the author share; it is filled only in the Club section.
public sealed record BlogListItemDto(BlogDto Blog, BlogListSection Section, string? ClubName);
