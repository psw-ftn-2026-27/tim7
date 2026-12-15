using Exploration.Contracts;
using Payment.Application.Discounts;
using Payment.Application.Tokens;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;

namespace Payment.Application.DiscountManagement;

public sealed class DiscountManagementQueries
{
    private readonly IDiscountReadRepository _discountReadRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IPurchaseTokenReadRepository _purchaseTokenReadRepository;
    private readonly IExplorationApi _explorationApi;

    public DiscountManagementQueries(
        IDiscountReadRepository discountReadRepository,
        IDiscountRepository discountRepository,
        IPurchaseTokenReadRepository purchaseTokenReadRepository,
        IExplorationApi explorationApi)
    {
        _discountReadRepository = discountReadRepository;
        _discountRepository = discountRepository;
        _purchaseTokenReadRepository = purchaseTokenReadRepository;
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

    public async Task<DiscountStatisticsDto> GetDiscountStatisticsAsync(Guid authorId, Guid discountId)
    {
        var discount = await _discountRepository.GetByIdAsync(discountId);
        if (discount is null)
        {
            throw new NotFoundException("The discount does not exist.");
        }

        var (during, before) = discount.StatisticsPeriods(authorId, DateTime.UtcNow);
        var productIds = discount.Products.Select(product => product.EntityId).ToList();

        return new DiscountStatisticsDto(
            discount.Products.Select(product => new DiscountedProductDto(product.EntityId, product.Kind, product.Name)).ToList(),
            await CountSalesAsync(productIds, during),
            await CountSalesAsync(productIds, before));
    }

    private async Task<SalesPeriodDto> CountSalesAsync(List<Guid> productIds, DiscountPeriod period)
    {
        var purchaseCount = await _purchaseTokenReadRepository.CountPurchasesAsync(productIds, period.Start, period.End);
        return new SalesPeriodDto(period.Start, period.End, purchaseCount);
    }
}
