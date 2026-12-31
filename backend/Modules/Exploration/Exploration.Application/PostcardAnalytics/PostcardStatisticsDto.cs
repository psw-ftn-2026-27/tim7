namespace Exploration.Application.PostcardAnalytics;

// OpenedShare (a percentage from 0 to 100) and AverageTimeToOpeningInSeconds are not rounded.
// OpenedShare is null when there are no postcards, and the average when none of them was opened.
public sealed record PostcardStatisticsDto(
    int PostcardCount,
    decimal? OpenedShare,
    double? AverageTimeToOpeningInSeconds,
    int StartedExecutionCount,
    List<KeyPointPostcardsDto> TopKeyPoints,
    List<WeeklyPostcardsDto> WeeklyPostcards);
