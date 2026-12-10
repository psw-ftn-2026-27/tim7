using Exploration.Domain.Narrations;

namespace Exploration.Application.Narrations;

public interface ITourNarrationRepository
{
    Task<TourNarration?> GetByTourAsync(Guid tourId);
    void Add(TourNarration narration);
    void Remove(TourNarration narration);
}
