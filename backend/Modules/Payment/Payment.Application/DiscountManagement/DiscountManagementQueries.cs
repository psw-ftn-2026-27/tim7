using Exploration.Contracts;
using Payment.Application.Discounts;
using Payment.Domain.Discounts;

namespace Payment.Application.DiscountManagement;

public sealed class DiscountManagementQueries
{
    private readonly IDiscountReadRepository _discountReadRepository;
    private readonly IExplorationApi _explorationApi;

    public DiscountManagementQueries(IDiscountReadRepository discountReadRepository, IExplorationApi explorationApi)
    {
        _discountReadRepository = discountReadRepository;
        _explorationApi = explorationApi;
    }

    public Task<List<DiscountDto>> GetMyDiscountsAsync(Guid authorId)
    {
        return _discountReadRepository.GetByAuthorAsync(authorId, DateTime.UtcNow);
    }

    // Only tours for now; the author's treasure hunts join the list once the Games module offers them.
    public async Task<List<ProductForSaleDto>> GetMyProductsForSaleAsync(Guid authorId)
    {
        var tours = await _explorationApi.GetToursForSaleByAuthorAsync(authorId);

        return tours
            .Select(tour => new ProductForSaleDto(tour.TourId, DiscountedProductKind.Tour, tour.Name, tour.Amount.GetValueOrDefault()))
            .ToList();
    }
}
