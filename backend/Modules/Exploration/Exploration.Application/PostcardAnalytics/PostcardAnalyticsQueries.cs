using Exploration.Application.Postcards;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.Postcards;
using Shared.Domain.Exceptions;

namespace Exploration.Application.PostcardAnalytics;

public sealed class PostcardAnalyticsQueries
{
    private readonly ITourRepository _tourRepository;
    private readonly IPostcardRepository _postcardRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly PostcardStatisticsCalculator _statisticsCalculator;

    public PostcardAnalyticsQueries(
        ITourRepository tourRepository,
        IPostcardRepository postcardRepository,
        ITourExecutionRepository tourExecutionRepository,
        PostcardStatisticsCalculator statisticsCalculator)
    {
        _tourRepository = tourRepository;
        _postcardRepository = postcardRepository;
        _tourExecutionRepository = tourExecutionRepository;
        _statisticsCalculator = statisticsCalculator;
    }

    // Another author's tour and a missing tour give the same answer, as in the other queries of the author.
    public async Task<PostcardStatisticsDto> GetPostcardStatisticsAsync(Guid tourId, Guid authorId, DateOnly from, DateOnly to)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null || tour.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }
        var period = new StatisticsPeriod(from, to);
        var postcards = await _postcardRepository.GetByTourAsync(tour.Id);
        var executions = await _tourExecutionRepository.GetStartedFromPostcardByTourAsync(tour.Id);

        var statistics = _statisticsCalculator.Calculate(period, postcards, executions);

        return new PostcardStatisticsDto(
            statistics.PostcardCount,
            statistics.OpenedShare,
            statistics.AverageTimeToOpening?.TotalSeconds,
            statistics.StartedExecutionCount,
            statistics.TopKeyPoints.Select(keyPoint => new KeyPointPostcardsDto(keyPoint.KeyPointName, keyPoint.PostcardCount)).ToList(),
            statistics.WeeklyPostcards.Select(weekly => new WeeklyPostcardsDto(weekly.Week.Start, weekly.Week.End, weekly.PostcardCount)).ToList());
    }
}
