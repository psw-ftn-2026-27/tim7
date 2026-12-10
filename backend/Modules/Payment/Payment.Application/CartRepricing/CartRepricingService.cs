using Payment.Application.Carts;
using Payment.Application.Discounts;
using Payment.Domain.Carts;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;

namespace Payment.Application.CartRepricing;

// Called only by the scheduled jobs of a discount's start and end, never by a controller.
public sealed class CartRepricingService
{
    private readonly IDiscountRepository _discountRepository;
    private readonly IShoppingCartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly DiscountPricing _discountPricing;

    public CartRepricingService(
        IDiscountRepository discountRepository,
        IShoppingCartRepository cartRepository,
        IUnitOfWork unitOfWork,
        DiscountPricing discountPricing)
    {
        _discountRepository = discountRepository;
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
        _discountPricing = discountPricing;
    }

    public async Task StartDiscountAsync(Guid discountId)
    {
        var discount = await GetDiscountAsync(discountId);
        var carts = await GetCartsWithProductsAsync(discount);

        _discountPricing.Start(discount, carts, DateTime.UtcNow);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task EndDiscountAsync(Guid discountId)
    {
        var discount = await GetDiscountAsync(discountId);
        var carts = await GetCartsWithProductsAsync(discount);

        _discountPricing.End(discount, carts, DateTime.UtcNow);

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

    private Task<List<ShoppingCart>> GetCartsWithProductsAsync(Discount discount)
    {
        return _cartRepository.GetContainingAnyAsync(discount.Products.Select(product => product.EntityId).ToList());
    }
}
