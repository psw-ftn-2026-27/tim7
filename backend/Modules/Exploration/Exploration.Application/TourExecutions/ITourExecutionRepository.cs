using Exploration.Domain.TourExecutions;

namespace Exploration.Application.TourExecutions;

public interface ITourExecutionRepository
{
    Task<TourExecution?> GetActiveByTouristAsync(Guid touristId);
    Task<List<TourExecution>> GetByTouristAndTourAsync(Guid touristId, Guid tourId);
    void Add(TourExecution tourExecution);
}
