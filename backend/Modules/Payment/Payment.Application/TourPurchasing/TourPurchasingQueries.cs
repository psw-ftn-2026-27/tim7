using AutoMapper;
using Exploration.Contracts;
using Payment.Application.Carts;
using Payment.Application.Discounts;
using Payment.Application.Wallets;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;

namespace Payment.Application.TourPurchasing;

public sealed class TourPurchasingQueries
{
    private readonly IShoppingCartRepository _cartRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IMapper _mapper;

    public TourPurchasingQueries(IShoppingCartRepository cartRepository, IWalletRepository walletRepository, IDiscountRepository discountRepository, IExplorationApi explorationApi, IMapper mapper)
    {
        _cartRepository = cartRepository;
        _walletRepository = walletRepository;
        _discountRepository = discountRepository;
        _explorationApi = explorationApi;
        _mapper = mapper;
    }

    public async Task<TourOfferDto> GetTourOfferAsync(Guid userId, Guid entityId)
    {
        var tour = await _explorationApi.GetTourForSaleAsync(entityId);
        if (tour is null)
        {
            throw new NotFoundException("The tour does not exist.");
        }

        // A user without a wallet has a balance of zero, as in the administrator's list of balances.
        var wallet = await _walletRepository.GetByUserIdAsync(userId);
        var discount = await _discountRepository.GetActiveByProductAsync(tour.TourId, DateTime.UtcNow);

        int? discountedPrice = discount is not null && tour.Amount is not null ? discount.DiscountedPrice(tour.Amount.Value) : null;
        return new TourOfferDto(tour.Name, tour.Amount, wallet?.Balance() ?? 0, discountedPrice, discount?.Period.End);
    }

    public async Task<CartDto> GetMyCartAsync(Guid userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart is null)
        {
            return new CartDto([], 0);
        }

        return new CartDto(_mapper.Map<List<CartItemDto>>(cart.Items), cart.TotalPrice());
    }

    // A tour that is no longer for sale in the Exploration module is left out.
    public async Task<List<DiscountedTourDto>> GetDiscountedToursAsync()
    {
        var discounts = await _discountRepository.GetActiveAsync(DateTime.UtcNow);

        var discountedTours = new List<DiscountedTourDto>();
        foreach (var discount in discounts)
        {
            foreach (var product in discount.Products.Where(product => product.Kind == DiscountedProductKind.Tour))
            {
                var tour = await _explorationApi.GetTourForSaleAsync(product.EntityId);
                if (tour is not null && IsForSale(tour))
                {
                    var originalPrice = tour.Amount.GetValueOrDefault();
                    discountedTours.Add(new DiscountedTourDto(tour.TourId, tour.Name, discount.Percentage, originalPrice, discount.DiscountedPrice(originalPrice)));
                }
            }
        }

        return discountedTours;
    }

    // Published and decided to be paid, as in TourPurchasingService; IsFree is null while the tour is a draft.
    private static bool IsForSale(TourForSaleDto tour)
    {
        return tour.IsPublished && tour.IsFree == false;
    }
}
