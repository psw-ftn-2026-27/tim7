using Social.Domain.PreparedTourBlogs;

namespace Social.Application.TourBlogPreparation;

// The same view whether the prepared blog is stored or still composed from the visited key points.
public sealed record PreparedTourBlogDto(
    Guid TourExecutionId,
    Guid TourId,
    Guid AuthorId,
    string Title,
    PreparedTourBlogStatus Status,
    List<string> UnassignedImages,
    List<TourBlogSectionDto> Sections);
