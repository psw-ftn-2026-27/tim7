using Exploration.Application.Tours;

namespace Exploration.Application.PostcardSending;

// What the form starts from: the key point's data with its whole story, and the excerpt used when the tourist selects none.
public sealed record PostcardDraftDto(
    string KeyPointName,
    string Image,
    LocationDto Location,
    string Story,
    string Excerpt);
