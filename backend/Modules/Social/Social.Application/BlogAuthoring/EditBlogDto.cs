using Social.Domain.Blogs;

namespace Social.Application.BlogAuthoring;

// KeptImages are addresses of images the blog already has; new image files travel next to this DTO.
// A form without any kept address binds KeptImages as null, which means the author keeps no image.
// An empty city field binds City as null, which removes the blog's city.
// A form without any category binds Categories as null, which removes the blog's categories.
public sealed record EditBlogDto(string Title, string Description, List<string>? KeptImages, string? City, List<BlogCategory>? Categories);
