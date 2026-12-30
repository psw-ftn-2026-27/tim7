using Exploration.Contracts;
using Payment.Application.Discounts;
using Payment.Application.Tokens;
using Payment.Application.Wallets;
using Payment.Domain.Sales;
using Payment.Domain.Wallets;

namespace Payment.Application.SalesAnalytics;

public sealed class SalesAnalyticsQueries
{
    private const string UnknownTourName = "Unknown tour";

    private readonly IWalletRepository _walletRepository;
    private readonly IPurchaseTokenRepository _purchaseTokenRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly SalesCalculator _salesCalculator;

    public SalesAnalyticsQueries(
        IWalletRepository walletRepository,
        IPurchaseTokenRepository purchaseTokenRepository,
        IDiscountRepository discountRepository,
        IExplorationApi explorationApi,
        SalesCalculator salesCalculator)
    {
        _walletRepository = walletRepository;
        _purchaseTokenRepository = purchaseTokenRepository;
        _discountRepository = discountRepository;
        _explorationApi = explorationApi;
        _salesCalculator = salesCalculator;
    }

    // Only tours for now, the same as the products an author can put on a discount.
    public async Task<List<AuthorProductDto>> GetMyProductsAsync(Guid authorId)
    {
        var toursForSale = await _explorationApi.GetToursForSaleByAuthorAsync(authorId);
        var tourIdsForSale = toursForSale.Select(tour => tour.TourId).ToList();
        var productIds = _salesCalculator.AuthorProductIds(tourIdsForSale, await GetTransactionsAsync(authorId));

        var tourIdsNoLongerForSale = productIds.Except(tourIdsForSale).ToList();
        var toursNoLongerForSale = await _explorationApi.GetToursByIdsAsync(tourIdsNoLongerForSale);

        var products = toursForSale.Select(tour => new AuthorProductDto(tour.TourId, tour.Name, true)).ToList();
        products.AddRange(tourIdsNoLongerForSale.Select(tourId => new AuthorProductDto(
            tourId,
            toursNoLongerForSale.FirstOrDefault(tour => tour.TourId == tourId)?.Name ?? UnknownTourName,
            false)));
        return products;
    }

    public async Task<SalesAnalyticsDto> GetSalesAnalyticsAsync(Guid authorId, DateOnly from, DateOnly to, Guid? productId)
    {
        var period = new SalesPeriod(from, to);
        var toursForSale = await _explorationApi.GetToursForSaleByAuthorAsync(authorId);
        var transactions = await GetTransactionsAsync(authorId);
        var productIds = _salesCalculator.AuthorProductIds(toursForSale.Select(tour => tour.TourId).ToList(), transactions);
        var tokens = await _purchaseTokenRepository.GetByEntityIdsAsync(productIds);
        var discounts = await _discountRepository.GetByAuthorAsync(authorId);

        var report = _salesCalculator.Calculate(period, productId, productIds, transactions, tokens, discounts);

        return new SalesAnalyticsDto(
            report.SaleCount,
            report.Revenue,
            report.BuyerCount,
            report.AveragePrice,
            report.DiscountShare,
            report.WeeklyRevenues.Select(weekly => new WeeklyRevenueDto(weekly.Week.Start, weekly.Week.End, weekly.Revenue)).ToList());
    }

    // A user without a wallet has not sold anything yet.
    private async Task<IReadOnlyList<Transaction>> GetTransactionsAsync(Guid authorId)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(authorId);
        return wallet?.Transactions ?? [];
    }
}
