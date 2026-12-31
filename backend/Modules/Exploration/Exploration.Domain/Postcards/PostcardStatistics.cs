namespace Exploration.Domain.Postcards;

// The opened share (a percentage from 0 to 100) is null without postcards, and the average time to opening without opened ones.
public sealed record PostcardStatistics(
    int PostcardCount,
    decimal? OpenedShare,
    TimeSpan? AverageTimeToOpening,
    int StartedExecutionCount,
    IReadOnlyList<KeyPointPostcards> TopKeyPoints,
    IReadOnlyList<WeeklyPostcards> WeeklyPostcards);
