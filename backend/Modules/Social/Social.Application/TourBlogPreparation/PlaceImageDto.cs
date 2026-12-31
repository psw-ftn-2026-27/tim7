namespace Social.Application.TourBlogPreparation;

// Position is counted from zero among the images the section has without the moved one.
public sealed record PlaceImageDto(string Address, Guid KeyPointId, int Position);
