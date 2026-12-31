using Exploration.Application.Tours;

namespace Exploration.Application.PostcardSending;

// Shown to anyone who has the link, so it carries nothing about the tourist, the secret or the rest of the story.
// TourId is null when the tour is not published, because the postcard then does not invite to it.
public sealed record PostcardDto(
    string KeyPointName,
    string Image,
    LocationDto Location,
    string Excerpt,
    string? Message,
    Guid? TourId);
