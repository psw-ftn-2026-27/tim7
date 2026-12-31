using Exploration.Application.TourExecutionBrowsing;
using Exploration.Application.TourExecutionTracking;
using Exploration.Contracts;
using Shared.Domain;

namespace Exploration.Application.TourExecutions;

public interface ITourExecutionReadRepository
{
    Task<ActiveTourExecutionDto?> GetActiveByTouristAsync(Guid touristId);
    Task<List<DiscoveredSecretDto>> GetDiscoveredSecretsAsync(Guid tourId, Guid touristId);
    Task<TouristProgressDto?> GetTouristProgressAsync(Guid touristId, Guid tourId, DateTime until);
    Task<List<CompletedTourExecutionDto>> GetCompletedByTouristAsync(Guid touristId);
    Task<List<VisitedKeyPointDto>> GetVisitedKeyPointsAsync(Guid tourExecutionId);
    Task<PageResult<TourExecutionSummaryDto>> GetByTouristAsync(Guid touristId, DateTime now, int page, int pageSize);
    Task<TourExecutionRouteDto> GetRouteAsync(Guid tourExecutionId);
    Task<List<string>> GetFavoriteTagsAsync(Guid touristId, int maximumCount);
}
