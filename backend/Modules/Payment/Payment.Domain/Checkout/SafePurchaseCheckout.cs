using Payment.Domain.Carts;
using Payment.Domain.Discounts;
using Payment.Domain.SafePurchases;
using Payment.Domain.Tokens;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Checkout;

public sealed class SafePurchaseCheckout
{
    // Everything is checked before anything changes, so a rejected purchase leaves the wallets and the cart as they were.
    // The price is nullable because a tour that is not for sale (free or a draft) has none. The option is null when the
    // author never turned it on, the discount when none is active, the earlier purchase when the buyer has none for the
    // tour, and the cart when the buyer has none.
    public SafePurchase Buy(
        Guid tourId,
        Guid authorId,
        int? price,
        bool isForSale,
        SafePurchaseOption? option,
        Discount? activeDiscount,
        IReadOnlyCollection<Guid> boughtEntityIds,
        SafePurchase? earlierPurchase,
        Wallet buyerWallet,
        Wallet authorWallet,
        ShoppingCart? cart,
        DateTime now)
    {
        var obstacle = FindObstacle(buyerWallet.UserId, tourId, authorId, isForSale, option, activeDiscount, boughtEntityIds, earlierPurchase);
        if (obstacle is not null)
        {
            throw new DomainException(obstacle);
        }

        var purchase = new SafePurchase(buyerWallet.UserId, tourId, authorId, price.GetValueOrDefault(), now);
        if (purchase.FullPrice > buyerWallet.AvailableBalance())
        {
            throw new DomainException("There is not enough available EC in the wallet for the full price.");
        }

        buyerWallet.Spend(tourId, purchase.MinimumPrice, now);
        authorWallet.Earn(tourId, purchase.MinimumPrice, now);
        buyerWallet.Reserve(tourId, purchase.FullPrice - purchase.MinimumPrice);

        if (cart is not null && cart.Items.Any(item => item.EntityId == tourId))
        {
            cart.RemoveItem(tourId);
        }

        return purchase;
    }

    // Whether the offer may show a safe purchase. The available balance is checked only when the tourist buys.
    public bool IsAvailable(
        Guid buyerId,
        Guid tourId,
        Guid authorId,
        bool isForSale,
        SafePurchaseOption? option,
        Discount? activeDiscount,
        IReadOnlyCollection<Guid> boughtEntityIds,
        SafePurchase? earlierPurchase)
    {
        return FindObstacle(buyerId, tourId, authorId, isForSale, option, activeDiscount, boughtEntityIds, earlierPurchase) is null;
    }

    // Returns the token that keeps a fully completed tour available for good, or null for any other outcome.
    public PurchaseToken? Settle(SafePurchase purchase, Wallet buyerWallet, Wallet authorWallet, DateTime now)
    {
        if (purchase.FinalPrice is null)
        {
            throw new DomainException("Only a concluded safe purchase can be settled.");
        }

        buyerWallet.ReleaseReservation(purchase.TourId);

        var difference = purchase.FinalPrice.Value - purchase.MinimumPrice;
        if (difference > 0)
        {
            buyerWallet.Spend(purchase.TourId, difference, now);
            authorWallet.Earn(purchase.TourId, difference, now);
        }

        return purchase.Outcome == SafePurchaseOutcome.Completed
            ? new PurchaseToken(purchase.BuyerId, purchase.TourId, purchase.FinalPrice.Value, now)
            : null;
    }

    private static string? FindObstacle(
        Guid buyerId,
        Guid tourId,
        Guid authorId,
        bool isForSale,
        SafePurchaseOption? option,
        Discount? activeDiscount,
        IReadOnlyCollection<Guid> boughtEntityIds,
        SafePurchase? earlierPurchase)
    {
        if (!isForSale)
        {
            return "The tour is not for sale.";
        }
        if (authorId == buyerId)
        {
            return "You cannot buy your own tour.";
        }
        if (option is null || !option.IsEnabled)
        {
            return "The author does not offer safe purchase for this tour.";
        }
        if (activeDiscount is not null)
        {
            return "Safe purchase is not possible while the tour is on a discount.";
        }
        if (boughtEntityIds.Contains(tourId))
        {
            return "You have already bought this tour.";
        }
        if (earlierPurchase is not null)
        {
            return "You have already used safe purchase for this tour.";
        }

        return null;
    }
}
