using Exploration.Domain.TourExecutions;

namespace Exploration.Application.TourExecutions;

public interface ITourExecutionRepository
{
    Task<TourExecution?> GetByIdAndTouristAsync(Guid tourExecutionId, Guid touristId);
    Task<TourExecution?> GetActiveByTouristAsync(Guid touristId);
    Task<List<TourExecution>> GetByTouristAndTourAsync(Guid touristId, Guid tourId);
    Task<List<TourExecution>> GetEndedByTouristAsync(Guid touristId);
    Task<TourExecution> GetLatestByTouristAndTourAsync(Guid touristId, Guid tourId);
    Task<List<TourExecution>> GetStartedFromPostcardByTourAsync(Guid tourId);
    void Add(TourExecution tourExecution);
}
