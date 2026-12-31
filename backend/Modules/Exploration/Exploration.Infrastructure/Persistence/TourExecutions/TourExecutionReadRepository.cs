using Exploration.Application.TourExecutions;
using Exploration.Application.TourExecutionBrowsing;
using Exploration.Application.TourExecutionTracking;
using Exploration.Application.Tours;
using Exploration.Contracts;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Exploration.Infrastructure.Persistence.TourExecutions;

internal sealed class TourExecutionReadRepository : ITourExecutionReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourExecutionReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // The tour is read whatever its status, and its next key point is the first uncompleted by order whether it is public or not.
    // Only the completed key points carry their secrets.
    // Every recording counts, current or outdated: a session of a tour archived in the meantime goes on with the recordings as they are.
    public Task<ActiveTourExecutionDto?> GetActiveByTouristAsync(Guid touristId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.Status == TourExecutionStatus.Active)
            .Join(_dbContext.Tours,
                execution => execution.TourId,
                tour => tour.Id,
                (execution, tour) => new ActiveTourExecutionDto(
                    execution.Id,
                    tour.Id,
                    tour.Name,
                    new LocationDto(execution.LastKnownLocation.Latitude, execution.LastKnownLocation.Longitude),
                    tour.KeyPoints
                        .Where(keyPoint => execution.KeyPointCompletions.Any(completion => completion.KeyPointId == keyPoint.Id))
                        .OrderBy(keyPoint => keyPoint.Order)
                        .Select(keyPoint => new CompletedKeyPointDto(
                            keyPoint.Id,
                            keyPoint.Order,
                            keyPoint.Name,
                            keyPoint.Description,
                            execution.KeyPointCompletions
                                .Where(completion => completion.KeyPointId == keyPoint.Id)
                                .Select(completion => completion.CompletedAt)
                                .First(),
                            keyPoint.Secret))
                        .ToList(),
                    tour.KeyPoints
                        .Where(keyPoint => !execution.KeyPointCompletions.Any(completion => completion.KeyPointId == keyPoint.Id))
                        .OrderBy(keyPoint => keyPoint.Order)
                        .Select(keyPoint => new TourExecutionKeyPointDto(
                            keyPoint.Id,
                            keyPoint.Name,
                            keyPoint.Description,
                            keyPoint.Image,
                            new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude)))
                        .FirstOrDefault(),
                    _dbContext.TourNarrations.Any(narration => narration.TourId == tour.Id),
                    tour.KeyPoints
                        .Where(keyPoint => _dbContext.TourNarrations
                            .Where(narration => narration.TourId == tour.Id)
                            .SelectMany(narration => narration.Recordings)
                            .Any(recording => recording.KeyPointId == keyPoint.Id))
                        .OrderBy(keyPoint => keyPoint.Order)
                        .Select(keyPoint => keyPoint.Id)
                        .ToList()))
            .FirstOrDefaultAsync();
    }

    // Completions from all of the tourist's sessions of the tour, whatever their status; each key point once, with its earliest completion.
    public Task<List<DiscoveredSecretDto>> GetDiscoveredSecretsAsync(Guid tourId, Guid touristId)
    {
        var completions = _dbContext.TourExecutions
            .Where(execution => execution.TourId == tourId && execution.TouristId == touristId)
            .SelectMany(execution => execution.KeyPointCompletions);

        return _dbContext.Tours
            .Where(tour => tour.Id == tourId)
            .SelectMany(tour => tour.KeyPoints)
            .Where(keyPoint => completions.Any(completion => completion.KeyPointId == keyPoint.Id))
            .OrderBy(keyPoint => keyPoint.Order)
            .Select(keyPoint => new DiscoveredSecretDto(
                keyPoint.Id,
                keyPoint.Name,
                keyPoint.Secret,
                completions
                    .Where(completion => completion.KeyPointId == keyPoint.Id)
                    .Min(completion => completion.CompletedAt)))
            .ToListAsync();
    }

    // The best session counts, whatever its status; a tourist who never started the tour has zero completed key points.
    public Task<TouristProgressDto?> GetTouristProgressAsync(Guid touristId, Guid tourId, DateTime until)
    {
        return _dbContext.Tours
            .Where(tour => tour.Id == tourId)
            .Select(tour => new TouristProgressDto(
                _dbContext.TourExecutions
                    .Where(execution => execution.TourId == tour.Id && execution.TouristId == touristId)
                    .Select(execution => execution.KeyPointCompletions.Count(completion => completion.CompletedAt <= until))
                    .OrderByDescending(completedCount => completedCount)
                    .FirstOrDefault(),
                tour.KeyPoints.Count))
            .FirstOrDefaultAsync();
    }

    public Task<List<CompletedTourExecutionDto>> GetCompletedByTouristAsync(Guid touristId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.Status == TourExecutionStatus.Completed)
            .Join(_dbContext.Tours,
                execution => execution.TourId,
                tour => tour.Id,
                (execution, tour) => new { execution.Id, execution.TourId, tour.Name, execution.EndedAt })
            .OrderByDescending(completed => completed.EndedAt)
            .Select(completed => new CompletedTourExecutionDto(completed.Id, completed.TourId, completed.Name, completed.EndedAt!.Value))
            .ToListAsync();
    }

    public Task<List<VisitedKeyPointDto>> GetVisitedKeyPointsAsync(Guid tourExecutionId)
    {
        var completions = _dbContext.TourExecutions
            .Where(execution => execution.Id == tourExecutionId)
            .SelectMany(execution => execution.KeyPointCompletions);

        return _dbContext.Tours
            .SelectMany(tour => tour.KeyPoints)
            .Where(keyPoint => completions.Any(completion => completion.KeyPointId == keyPoint.Id))
            .OrderBy(keyPoint => keyPoint.Order)
            .Select(keyPoint => new VisitedKeyPointDto(
                keyPoint.Id,
                keyPoint.Order,
                keyPoint.Name,
                keyPoint.Location.Latitude,
                keyPoint.Location.Longitude,
                keyPoint.IsPublic))
            .ToListAsync();
    }

    // The duration repeats TourExecution.DurationUntil over the period bounds, so the list loads no session with its path.
    // For the same reason CanBeResumed repeats the rules of TourExecution.Resume and the latest session rule of TourExecutionStarter.Resume.
    public async Task<PageResult<TourExecutionSummaryDto>> GetByTouristAsync(Guid touristId, DateTime now, int page, int pageSize)
    {
        var executions = _dbContext.TourExecutions.Where(execution => execution.TouristId == touristId);
        var earliestResumableActivity = now - TourExecution.ResumeWindow;

        var totalCount = await executions.CountAsync();
        var items = await executions
            .OrderByDescending(execution => execution.StartedAt)
            .ThenBy(execution => execution.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(execution => new TourExecutionSummaryDto(
                execution.Id,
                _dbContext.Tours
                    .Where(tour => tour.Id == execution.TourId)
                    .Select(tour => tour.Name)
                    .First(),
                execution.Status,
                execution.StartedAt,
                execution.Periods.Any()
                    ? execution.Periods.Sum(period => ((period.EndedAt ?? now) - period.StartedAt).TotalSeconds)
                    : ((execution.EndedAt ?? now) - execution.StartedAt).TotalSeconds,
                execution.CompletionPercentage,
                execution.Status == TourExecutionStatus.Abandoned
                    && execution.LastActivityAt >= earliestResumableActivity
                    && !executions.Any(other => other.TourId == execution.TourId && other.StartedAt > execution.StartedAt)))
            .ToListAsync();

        return new PageResult<TourExecutionSummaryDto>(items, totalCount);
    }

    // An uncompleted key point that is not public leaves with its ID only, so its name and location stay hidden.
    public Task<TourExecutionRouteDto> GetRouteAsync(Guid tourExecutionId)
    {
        return _dbContext.TourExecutions
            .Where(execution => execution.Id == tourExecutionId)
            .Join(_dbContext.Tours,
                execution => execution.TourId,
                tour => tour.Id,
                (execution, tour) => new TourExecutionRouteDto(
                    tour.Id,
                    tour.Name,
                    tour.Status == TourStatus.Published,
                    execution.Periods
                        .OrderBy(period => period.StartedAt)
                        .Select(period => new WalkedPeriodDto(
                            period.Path
                                .OrderBy(point => point.RecordedAt)
                                .Select(point => new LocationDto(point.Location.Latitude, point.Location.Longitude))
                                .ToList()))
                        .ToList(),
                    tour.KeyPoints
                        .Where(keyPoint => keyPoint.IsPublic
                            || execution.KeyPointCompletions.Any(completion => completion.KeyPointId == keyPoint.Id))
                        .OrderBy(keyPoint => keyPoint.Order)
                        .Select(keyPoint => new RouteKeyPointDto(
                            keyPoint.Id,
                            keyPoint.Name,
                            new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude),
                            execution.KeyPointCompletions
                                .Where(completion => completion.KeyPointId == keyPoint.Id)
                                .Select(completion => (DateTime?)completion.CompletedAt)
                                .FirstOrDefault()))
                        .ToList(),
                    tour.KeyPoints
                        .Where(keyPoint => !keyPoint.IsPublic
                            && !execution.KeyPointCompletions.Any(completion => completion.KeyPointId == keyPoint.Id))
                        .Select(keyPoint => keyPoint.Id)
                        .ToList()))
            .FirstAsync();
    }

    // Starts from the tours and not from the sessions, so a tour counts once however many times it was completed.
    public Task<List<string>> GetFavoriteTagsAsync(Guid touristId, int maximumCount)
    {
        return _dbContext.Tours
            .Where(tour => _dbContext.TourExecutions.Any(execution =>
                execution.TouristId == touristId
                && execution.TourId == tour.Id
                && execution.Status == TourExecutionStatus.Completed))
            .SelectMany(tour => tour.Tags, (tour, tag) => new { tour.Id, Tag = tag })
            .Distinct()
            .GroupBy(tourTag => tourTag.Tag)
            .OrderByDescending(tours => tours.Count())
            .ThenBy(tours => tours.Key)
            .Take(maximumCount)
            .Select(tours => tours.Key)
            .ToListAsync();
    }
}
