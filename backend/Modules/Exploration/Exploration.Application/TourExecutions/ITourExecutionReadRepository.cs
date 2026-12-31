using Exploration.Application.TourExecutionTracking;
using Exploration.Contracts;

namespace Exploration.Application.TourExecutions;

public interface ITourExecutionReadRepository
{
    Task<ActiveTourExecutionDto?> GetActiveByTouristAsync(Guid touristId);
    Task<List<DiscoveredSecretDto>> GetDiscoveredSecretsAsync(Guid tourId, Guid touristId);
    Task<TouristProgressDto?> GetTouristProgressAsync(Guid touristId, Guid tourId, DateTime until);
    Task<List<CompletedTourExecutionDto>> GetCompletedByTouristAsync(Guid touristId);
    Task<List<VisitedKeyPointDto>> GetVisitedKeyPointsAsync(Guid tourExecutionId);
}
