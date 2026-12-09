namespace Social.Application.BlogAuthoring;

// An empty city field binds City as null, which means the blog has no city.
public sealed record CreateBlogDto(string Title, string Description, string? City);
