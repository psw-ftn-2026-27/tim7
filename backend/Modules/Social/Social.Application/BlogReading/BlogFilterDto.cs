using Social.Domain.Blogs;

namespace Social.Application.BlogReading;

// A list request without a category binds Category as null, which means the list is not filtered.
public sealed record BlogFilterDto(BlogCategory? Category);
