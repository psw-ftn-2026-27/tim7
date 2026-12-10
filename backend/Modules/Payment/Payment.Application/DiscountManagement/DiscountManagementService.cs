using Exploration.Contracts;
using Payment.Application.Carts;
using Payment.Application.Discounts;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;

namespace Payment.Application.DiscountManagement;

public sealed class DiscountManagementService
{
    private readonly IDiscountRepository _discountRepository;
    private readonly IShoppingCartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExplorationApi _explorationApi;
    private readonly IDiscountJobScheduler _discountJobScheduler;
    private readonly DiscountPlanning _discountPlanning;
    private readonly DiscountPricing _discountPricing;

    public DiscountManagementService(
        IDiscountRepository discountRepository,
        IShoppingCartRepository cartRepository,
        IUnitOfWork unitOfWork,
        IExplorationApi explorationApi,
        IDiscountJobScheduler discountJobScheduler,
        DiscountPlanning discountPlanning,
        DiscountPricing discountPricing)
    {
        _discountRepository = discountRepository;
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
        _explorationApi = explorationApi;
        _discountJobScheduler = discountJobScheduler;
        _discountPlanning = discountPlanning;
        _discountPricing = discountPricing;
    }

    public async Task<Guid> CreateDiscountAsync(Guid authorId, List<Guid> productIds, int percentage, DateTime start, DateTime end)
    {
        var productsForSale = await GetProductsForSaleAsync(authorId);
        var otherDiscounts = await _discountRepository.GetByAuthorAsync(authorId);

        var discount = _discountPlanning.Create(authorId, productIds, productsForSale, percentage, new DiscountPeriod(start, end), otherDiscounts, DateTime.UtcNow);
        _discountRepository.Add(discount);

        await _discountJobScheduler.ScheduleStartAsync(discount.Id, discount.Period.Start);
        await _discountJobScheduler.ScheduleEndAsync(discount.Id, discount.Period.End);
        await _unitOfWork.SaveChangesAsync();
        return discount.Id;
    }

    public async Task ChangeDiscountAsync(Guid authorId, Guid discountId, List<Guid> productIds, int percentage, DateTime start, DateTime end)
    {
        var discount = await GetDiscountAsync(discountId);
        var productsForSale = await GetProductsForSaleAsync(authorId);
        var otherDiscounts = await _discountRepository.GetByAuthorAsync(authorId);

        _discountPlanning.Change(discount, authorId, productIds, productsForSale, percentage, new DiscountPeriod(start, end), otherDiscounts, DateTime.UtcNow);

        await _discountJobScheduler.ScheduleStartAsync(discount.Id, discount.Period.Start);
        await _discountJobScheduler.ScheduleEndAsync(discount.Id, discount.Period.End);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteDiscountAsync(Guid authorId, Guid discountId)
    {
        var discount = await GetDiscountAsync(discountId);

        discount.EnsureCanBeDeleted(authorId, DateTime.UtcNow);
        _discountRepository.Remove(discount);

        await _discountJobScheduler.CancelStartAsync(discount.Id);
        await _discountJobScheduler.CancelEndAsync(discount.Id);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task EndDiscountEarlyAsync(Guid authorId, Guid discountId)
    {
        var discount = await GetDiscountAsync(discountId);
        var carts = await _cartRepository.GetContainingAnyAsync(discount.Products.Select(product => product.EntityId).ToList());
        var now = DateTime.UtcNow;

        discount.EndEarly(authorId, now);
        _discountPricing.End(discount, carts, now);

        await _discountJobScheduler.CancelEndAsync(discount.Id);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Discount> GetDiscountAsync(Guid discountId)
    {
        var discount = await _discountRepository.GetByIdAsync(discountId);
        if (discount is null)
        {
            throw new NotFoundException("The discount does not exist.");
        }

        return discount;
    }

    // Only tours for now; the author's treasure hunts join the list once the Games module offers them.
    private async Task<List<DiscountedProduct>> GetProductsForSaleAsync(Guid authorId)
    {
        var tours = await _explorationApi.GetToursForSaleByAuthorAsync(authorId);
        return tours.Select(tour => new DiscountedProduct(tour.TourId, DiscountedProductKind.Tour, tour.Name)).ToList();
    }
}
