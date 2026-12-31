using Exploration.Application.Tours;

namespace Exploration.Application.PostcardSending;

// Shown to anyone who has the link, so it carries nothing about the tourist, the secret or the rest of the story.
public sealed record PostcardDto(
    string KeyPointName,
    string Image,
    LocationDto Location,
    string Excerpt,
    string? Message);
