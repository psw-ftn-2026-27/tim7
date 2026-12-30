using Social.Domain.Blogs;

namespace Social.Application.Blogs;

// TourId and Sections belong to a tour blog; an ordinary blog has no tour and no sections.
public sealed record BlogDto(
    Guid Id,
    Guid AuthorId,
    string Title,
    string Description,
    DateTime CreatedAt,
    List<string> Images,
    BlogStatus Status,
    DateTime? LastModifiedAt,
    string? City,
    List<BlogCategory> Categories,
    List<CommentDto> Comments,
    int Score,
    BlogVoteType? MyVote,
    Guid? TourId,
    List<BlogSectionDto> Sections);
