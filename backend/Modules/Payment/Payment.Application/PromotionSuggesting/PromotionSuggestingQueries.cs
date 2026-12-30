using Exploration.Contracts;
using Payment.Application.Discounts;
using Payment.Application.Wallets;
using Payment.Domain.Promotions;
using Payment.Domain.Sales;

namespace Payment.Application.PromotionSuggesting;

public sealed class PromotionSuggestingQueries
{
    private readonly IWalletRepository _walletRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly PromotionAdvisor _promotionAdvisor;

    public PromotionSuggestingQueries(
        IWalletRepository walletRepository,
        IDiscountRepository discountRepository,
        IExplorationApi explorationApi,
        PromotionAdvisor promotionAdvisor)
    {
        _walletRepository = walletRepository;
        _discountRepository = discountRepository;
        _explorationApi = explorationApi;
        _promotionAdvisor = promotionAdvisor;
    }

    // Only tours for now, the same as the products an author can put on a discount.
    public async Task<PromotionSuggestionDto> GetPromotionSuggestionAsync(Guid authorId, DateOnly from, DateOnly to)
    {
        var salesPeriod = new SalesPeriod(from, to);
        var tours = await _explorationApi.GetToursForSaleByAuthorAsync(authorId);
        var candidates = tours.Select(tour => new PromotionCandidate(tour.TourId, tour.Name, tour.Amount.GetValueOrDefault())).ToList();
        var wallet = await _walletRepository.GetByUserIdAsync(authorId);
        var discounts = await _discountRepository.GetByAuthorAsync(authorId);

        // A user without a wallet has not sold anything yet.
        var suggestion = _promotionAdvisor.Suggest(authorId, salesPeriod, candidates, wallet?.Transactions ?? [], discounts, DateTime.UtcNow);

        return new PromotionSuggestionDto(
            suggestion.LeastSoldProducts.Select(product => new LeastSoldProductDto(product.EntityId, product.Name, product.SaleCount, product.HasDiscount)).ToList(),
            suggestion.SuggestedProducts.Select(product => new SuggestedProductDto(product.EntityId, product.Name, product.OriginalPrice, product.DiscountedPrice)).ToList(),
            PromotionAdvisor.Percentage,
            PromotionAdvisor.LengthInDays,
            suggestion.NoSuggestionReason);
    }
}
