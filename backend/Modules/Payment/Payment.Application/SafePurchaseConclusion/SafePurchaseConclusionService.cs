using Exploration.Contracts;
using Payment.Application.SafePurchases;
using Payment.Application.Tokens;
using Payment.Application.Wallets;
using Payment.Domain.Checkout;
using Shared.Domain.Exceptions;

namespace Payment.Application.SafePurchaseConclusion;

// Called only by the periodic job, never by a controller.
public sealed class SafePurchaseConclusionService
{
    private readonly ISafePurchaseRepository _purchaseRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IPurchaseTokenRepository _tokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExplorationApi _explorationApi;
    private readonly SafePurchaseCheckout _checkout;

    public SafePurchaseConclusionService(
        ISafePurchaseRepository purchaseRepository,
        IWalletRepository walletRepository,
        IPurchaseTokenRepository tokenRepository,
        IUnitOfWork unitOfWork,
        IExplorationApi explorationApi,
        SafePurchaseCheckout checkout)
    {
        _purchaseRepository = purchaseRepository;
        _walletRepository = walletRepository;
        _tokenRepository = tokenRepository;
        _unitOfWork = unitOfWork;
        _explorationApi = explorationApi;
        _checkout = checkout;
    }

    // Safe to repeat: only ongoing purchases are loaded, so a concluded one is never processed again.
    public async Task ConcludeDueSafePurchasesAsync()
    {
        var now = DateTime.UtcNow;
        var purchases = await _purchaseRepository.GetOngoingAsync();
        var userIds = purchases.SelectMany(purchase => new[] { purchase.BuyerId, purchase.AuthorId }).Distinct().ToList();
        // Both wallets exist since the purchase was made.
        var wallets = await _walletRepository.GetByUserIdsAsync(userIds);

        foreach (var purchase in purchases)
        {
            var progress = await _explorationApi.GetTouristProgressAsync(purchase.BuyerId, purchase.TourId, purchase.ProgressCutoff(now));
            if (progress is null)
            {
                throw new NotFoundException("The tour does not exist.");
            }

            var completedShare = (decimal)progress.CompletedKeyPoints / progress.TotalKeyPoints;
            if (!purchase.IsDue(completedShare, now))
            {
                continue;
            }

            purchase.Conclude(completedShare, now);
            var token = _checkout.Settle(
                purchase,
                wallets.First(wallet => wallet.UserId == purchase.BuyerId),
                wallets.First(wallet => wallet.UserId == purchase.AuthorId),
                now);
            if (token is not null)
            {
                _tokenRepository.AddRange([token]);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
