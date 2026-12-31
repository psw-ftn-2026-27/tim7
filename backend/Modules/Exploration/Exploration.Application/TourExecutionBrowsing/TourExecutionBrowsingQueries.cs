using Exploration.Application.TourExecutions;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourExecutionBrowsing;

public sealed class TourExecutionBrowsingQueries
{
    private readonly ITourExecutionReadRepository _tourExecutionReadRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;

    public TourExecutionBrowsingQueries(
        ITourExecutionReadRepository tourExecutionReadRepository,
        ITourExecutionRepository tourExecutionRepository)
    {
        _tourExecutionReadRepository = tourExecutionReadRepository;
        _tourExecutionRepository = tourExecutionRepository;
    }

    public Task<PageResult<TourExecutionSummaryDto>> GetExecutionsAsync(Guid touristId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _tourExecutionReadRepository.GetByTouristAsync(touristId, DateTime.UtcNow, page, pageSize);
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
