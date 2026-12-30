using Exploration.Application.TourBrowsing;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Contracts;

namespace Exploration.Application;

public sealed class ExplorationApi : IExplorationApi
{
    private readonly ITourReadRepository _tourReadRepository;
    private readonly ITourExecutionReadRepository _tourExecutionReadRepository;

    public ExplorationApi(ITourReadRepository tourReadRepository, ITourExecutionReadRepository tourExecutionReadRepository)
    {
        _tourReadRepository = tourReadRepository;
        _tourExecutionReadRepository = tourExecutionReadRepository;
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

    public Task<TouristProgressDto?> GetTouristProgressAsync(Guid touristId, Guid tourId, DateTime until)
    {
        return _tourExecutionReadRepository.GetTouristProgressAsync(touristId, tourId, until);
    }

    public Task<List<CompletedTourExecutionDto>> GetCompletedTourExecutionsAsync(Guid touristId)
    {
        return _tourExecutionReadRepository.GetCompletedByTouristAsync(touristId);
    }

    public Task<List<VisitedKeyPointDto>> GetVisitedKeyPointsAsync(Guid tourExecutionId)
    {
        return _tourExecutionReadRepository.GetVisitedKeyPointsAsync(tourExecutionId);
    }
}
