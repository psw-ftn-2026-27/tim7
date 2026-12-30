using Exploration.Contracts;
using Payment.Application.Carts;
using Payment.Application.Discounts;
using Payment.Application.SafePurchases;
using Payment.Application.Tokens;
using Payment.Application.Wallets;
using Payment.Domain.Checkout;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.SafePurchasing;

public sealed class SafePurchasingService
{
    private readonly ISafePurchaseRepository _purchaseRepository;
    private readonly ISafePurchaseOptionRepository _optionRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IShoppingCartRepository _cartRepository;
    private readonly IPurchaseTokenRepository _tokenRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExplorationApi _explorationApi;
    private readonly SafePurchaseCheckout _checkout;

    public SafePurchasingService(
        ISafePurchaseRepository purchaseRepository,
        ISafePurchaseOptionRepository optionRepository,
        IWalletRepository walletRepository,
        IShoppingCartRepository cartRepository,
        IPurchaseTokenRepository tokenRepository,
        IDiscountRepository discountRepository,
        IUnitOfWork unitOfWork,
        IExplorationApi explorationApi,
        SafePurchaseCheckout checkout)
    {
        _purchaseRepository = purchaseRepository;
        _optionRepository = optionRepository;
        _walletRepository = walletRepository;
        _cartRepository = cartRepository;
        _tokenRepository = tokenRepository;
        _discountRepository = discountRepository;
        _unitOfWork = unitOfWork;
        _explorationApi = explorationApi;
        _checkout = checkout;
    }

    public async Task BuyTourSafelyAsync(Guid buyerId, Guid tourId)
    {
        var tour = await _explorationApi.GetTourForSaleAsync(tourId);
        if (tour is null)
        {
            throw new NotFoundException("The tour does not exist.");
        }

        var now = DateTime.UtcNow;
        var option = await _optionRepository.GetByTourIdAsync(tourId);
        var activeDiscount = await _discountRepository.GetActiveByProductAsync(tourId, now);
        var tokens = await _tokenRepository.GetByUserIdAsync(buyerId);
        var earlierPurchase = await _purchaseRepository.GetByBuyerAndTourAsync(buyerId, tourId);
        var buyerWallet = await GetOrCreateWalletAsync(buyerId);
        var authorWallet = await GetOrCreateWalletAsync(tour.AuthorId);
        var cart = await _cartRepository.GetByUserIdAsync(buyerId);

        var purchase = _checkout.Buy(
            tour.TourId,
            tour.AuthorId,
            tour.Amount,
            IsForSale(tour),
            option,
            activeDiscount,
            tokens.Select(token => token.EntityId).ToList(),
            earlierPurchase,
            buyerWallet,
            authorWallet,
            cart,
            now);
        _purchaseRepository.Add(purchase);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AbandonSafePurchaseAsync(Guid buyerId, Guid tourId)
    {
        var purchase = await _purchaseRepository.GetByBuyerAndTourAsync(buyerId, tourId);
        if (purchase is null)
        {
            throw new NotFoundException("The user has no safe purchase of the tour.");
        }

        var now = DateTime.UtcNow;
        var progress = await _explorationApi.GetTouristProgressAsync(buyerId, tourId, purchase.ProgressCutoff(now));
        if (progress is null)
        {
            throw new NotFoundException("The tour does not exist.");
        }

        var buyerWallet = await GetOrCreateWalletAsync(purchase.BuyerId);
        var authorWallet = await GetOrCreateWalletAsync(purchase.AuthorId);

        purchase.Abandon((decimal)progress.CompletedKeyPoints / progress.TotalKeyPoints, now);
        _checkout.Settle(purchase, buyerWallet, authorWallet, now);

        await _unitOfWork.SaveChangesAsync();
    }

    // A wallet that does not exist yet is created, as when an administrator deposits to a user without one.
    private async Task<Wallet> GetOrCreateWalletAsync(Guid userId)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId);
        if (wallet is null)
        {
            wallet = new Wallet(userId);
            _walletRepository.Add(wallet);
        }

        return wallet;
    }

    // Published and decided to be paid, as in TourPurchasingService; IsFree is null while the tour is a draft.
    private static bool IsForSale(TourForSaleDto tour)
    {
        return tour.IsPublished && tour.IsFree == false;
    }
}
