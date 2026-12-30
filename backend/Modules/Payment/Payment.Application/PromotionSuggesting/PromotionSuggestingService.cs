using Exploration.Contracts;
using Payment.Application.DiscountManagement;
using Payment.Application.Discounts;
using Payment.Domain.Discounts;
using Payment.Domain.Promotions;

namespace Payment.Application.PromotionSuggesting;

public sealed class PromotionSuggestingService
{
    private readonly IDiscountRepository _discountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExplorationApi _explorationApi;
    private readonly IDiscountJobScheduler _discountJobScheduler;
    private readonly DiscountPlanning _discountPlanning;
    private readonly PromotionAdvisor _promotionAdvisor;

    public PromotionSuggestingService(
        IDiscountRepository discountRepository,
        IUnitOfWork unitOfWork,
        IExplorationApi explorationApi,
        IDiscountJobScheduler discountJobScheduler,
        DiscountPlanning discountPlanning,
        PromotionAdvisor promotionAdvisor)
    {
        _discountRepository = discountRepository;
        _unitOfWork = unitOfWork;
        _explorationApi = explorationApi;
        _discountJobScheduler = discountJobScheduler;
        _discountPlanning = discountPlanning;
        _promotionAdvisor = promotionAdvisor;
    }

    // Only tours for now, the same as the products an author can put on a discount.
    public async Task<Guid> AcceptPromotionAsync(Guid authorId, List<Guid> productIds)
    {
        var tours = await _explorationApi.GetToursForSaleByAuthorAsync(authorId);
        var productsForSale = tours.Select(tour => new DiscountedProduct(tour.TourId, DiscountedProductKind.Tour, tour.Name)).ToList();
        var otherDiscounts = await _discountRepository.GetByAuthorAsync(authorId);

        // One moment for both the start and the check, because a discount cannot start in the past.
        var now = DateTime.UtcNow;
        var discount = _discountPlanning.Create(authorId, productIds, productsForSale, PromotionAdvisor.Percentage, _promotionAdvisor.ProposedPeriod(now), otherDiscounts, now);
        _discountRepository.Add(discount);

        await _discountJobScheduler.ScheduleStartAsync(discount.Id, discount.Period.Start);
        await _discountJobScheduler.ScheduleEndAsync(discount.Id, discount.Period.End);
        await _unitOfWork.SaveChangesAsync();
        return discount.Id;
    }
}
