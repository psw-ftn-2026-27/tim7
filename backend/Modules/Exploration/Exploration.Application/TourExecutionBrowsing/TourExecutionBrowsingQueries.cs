using Exploration.Application.TourExecutions;
using Exploration.Domain.TourExecutions;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed class TourExecutionBrowsingQueries
{
    private const int MaximumFavoriteTagCount = 5;

    private readonly ITourExecutionReadRepository _tourExecutionReadRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly TourExecutionStatisticsCalculator _statisticsCalculator;

    public TourExecutionBrowsingQueries(
        ITourExecutionReadRepository tourExecutionReadRepository,
        ITourExecutionRepository tourExecutionRepository,
        TourExecutionStatisticsCalculator statisticsCalculator)
    {
        _tourExecutionReadRepository = tourExecutionReadRepository;
        _tourExecutionRepository = tourExecutionRepository;
        _statisticsCalculator = statisticsCalculator;
    }

    public Task<PageResult<TourExecutionSummaryDto>> GetExecutionsAsync(Guid touristId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _tourExecutionReadRepository.GetByTouristAsync(touristId, DateTime.UtcNow, page, pageSize);
    }

    public async Task<TourExecutionStatisticsDto> GetExecutionStatisticsAsync(Guid touristId)
    {
        var executions = await _tourExecutionRepository.GetEndedByTouristAsync(touristId);
        var statistics = _statisticsCalculator.Calculate(executions);
        var favoriteTags = await _tourExecutionReadRepository.GetFavoriteTagsAsync(touristId, MaximumFavoriteTagCount);

        return new TourExecutionStatisticsDto(
            statistics.CompletedCount,
            statistics.AbandonedCount,
            statistics.CompletionPercentage,
            statistics.TotalDistanceInKilometers,
            statistics.AverageDuration?.TotalSeconds,
            favoriteTags);
    }

    // Another tourist's session and a missing one give the same answer, so the response does not reveal that the session exists.
    public async Task<TourExecutionDetailsDto> GetExecutionAsync(Guid tourExecutionId, Guid touristId)
    {
        var execution = await _tourExecutionRepository.GetByIdAndTouristAsync(tourExecutionId, touristId)
            ?? throw new NotFoundException($"Tour execution {tourExecutionId} does not exist.");
        var route = await _tourExecutionReadRepository.GetRouteAsync(execution.Id);

        return new TourExecutionDetailsDto(
            execution.Id,
            route.TourId,
            route.TourName,
            route.IsTourPublished,
            route.WalkedPeriods,
            route.KeyPoints
                .Select(keyPoint => new ExecutionKeyPointDto(
                    keyPoint.Id,
                    keyPoint.Name,
                    keyPoint.Location,
                    keyPoint.CompletedAt,
                    execution.HasMissed(keyPoint.Id)))
                .ToList(),
            route.HiddenKeyPointIds.Count(execution.HasMissed),
            execution.DurationUntil(DateTime.UtcNow).TotalSeconds,
            execution.DistanceInKilometers());
    }
}
