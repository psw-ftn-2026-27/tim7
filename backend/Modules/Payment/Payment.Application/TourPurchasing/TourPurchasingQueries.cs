using AutoMapper;
using Exploration.Contracts;
using Payment.Application.Carts;
using Payment.Application.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.TourPurchasing;

public sealed class TourPurchasingQueries
{
    private readonly IShoppingCartRepository _cartRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IMapper _mapper;

    public TourPurchasingQueries(IShoppingCartRepository cartRepository, IWalletRepository walletRepository, IExplorationApi explorationApi, IMapper mapper)
    {
        _cartRepository = cartRepository;
        _walletRepository = walletRepository;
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

        return new TourOfferDto(tour.Name, tour.Amount, wallet?.Balance() ?? 0);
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
}
