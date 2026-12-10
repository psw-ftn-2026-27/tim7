using Exploration.Application.TourBrowsing;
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

    public async Task<TourSummaryPage> GetPublishedToursAsync(string? name, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var search = new TourSearchDto(name, null, null, null, null, null, null, null, null);

        var tours = await _tourReadRepository.GetPublishedAsync(search, page, pageSize);

        var items = tours.Items
            .Select(tour => new TourSummaryDto(tour.Id, tour.Name))
            .ToList();
        return new TourSummaryPage(items, tours.TotalCount);
    }

    public Task<List<TourSummaryDto>> GetToursByIdsAsync(List<Guid> tourIds)
    {
        return _tourReadRepository.GetTourSummariesAsync(tourIds);
    }
}
