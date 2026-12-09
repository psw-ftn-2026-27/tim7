using Exploration.Application.Tours;
using Exploration.Contracts;

namespace Exploration.Application;

public sealed class ExplorationApi : IExplorationApi
{
    private readonly ITourReadRepository _tourReadRepository;

    public ExplorationApi(ITourReadRepository tourReadRepository)
    {
        _tourReadRepository = tourReadRepository;
    }

    public Task<TourForSaleDto?> GetTourForSaleAsync(Guid tourId)
    {
        return _tourReadRepository.GetTourForSaleAsync(tourId);
    }

    public Task<List<TourForSaleDto>> GetToursForSaleByAuthorAsync(Guid authorId)
    {
        return _tourReadRepository.GetToursForSaleByAuthorAsync(authorId);
    }
}
