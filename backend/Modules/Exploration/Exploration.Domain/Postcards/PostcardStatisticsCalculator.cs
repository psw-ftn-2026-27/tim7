using Exploration.Domain.TourExecutions;

namespace Exploration.Domain.Postcards;

public sealed class PostcardStatisticsCalculator
{
    private const int TopKeyPointCount = 3;

    // Receives everything the tour has, whatever the date: a postcard belongs to the period by the day it was made,
    // and a session started from a postcard by the day it was started.
    public PostcardStatistics Calculate(
        StatisticsPeriod period,
        IReadOnlyCollection<Postcard> tourPostcards,
        IReadOnlyCollection<TourExecution> executionsStartedFromPostcards)
    {
        var postcards = tourPostcards.Where(postcard => period.Contains(postcard.CreatedAt)).ToList();
        var timesToOpening = postcards
            .Where(postcard => postcard.OpenedAt is not null)
            .Select(postcard => postcard.OpenedAt!.Value - postcard.CreatedAt)
            .ToList();

        return new PostcardStatistics(
            postcards.Count,
            postcards.Count == 0 ? null : 100m * timesToOpening.Count / postcards.Count,
            timesToOpening.Count == 0 ? null : TimeSpan.FromSeconds(timesToOpening.Average(time => time.TotalSeconds)),
            executionsStartedFromPostcards.Count(execution => period.Contains(execution.StartedAt)),
            TopKeyPoints(postcards),
            CountByWeek(period, postcards));
    }

    // Key points cannot change once the tour is published, so all postcards of one key point carry the same name.
    private static List<KeyPointPostcards> TopKeyPoints(List<Postcard> postcards)
    {
        return postcards
            .GroupBy(postcard => postcard.KeyPointId)
            .Select(group => new KeyPointPostcards(group.First().KeyPointName, group.Count()))
            .OrderByDescending(keyPoint => keyPoint.PostcardCount)
            .ThenBy(keyPoint => keyPoint.KeyPointName)
            .Take(TopKeyPointCount)
            .ToList();
    }

    private static List<WeeklyPostcards> CountByWeek(StatisticsPeriod period, List<Postcard> postcards)
    {
        return period.Weeks()
            .Select(week => new WeeklyPostcards(week, postcards.Count(postcard => week.Contains(postcard.CreatedAt))))
            .ToList();
    }
}
