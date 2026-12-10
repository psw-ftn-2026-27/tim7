using Social.Domain.Blogs;

namespace Social.Application.BlogAuthoring;

// An empty city field binds City as null, which means the blog has no city.
// A form without any category binds Categories as null, which means the blog has no category.
public sealed record CreateBlogDto(string Title, string Description, string? City, List<BlogCategory>? Categories);
