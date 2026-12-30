using FluentAssertions;
using Payment.Domain.Carts;
using Payment.Domain.Checkout;
using Payment.Domain.Discounts;
using Payment.Domain.SafePurchases;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class SafePurchaseCheckoutTests
{
    private readonly SafePurchaseCheckout _checkout = new();
    private readonly DateTime _now = DateTime.UtcNow;
    private readonly Guid _tourId = Guid.NewGuid();
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly Wallet _buyerWallet = new(Guid.NewGuid());
    private readonly Wallet _authorWallet;

    public SafePurchaseCheckoutTests()
    {
        _authorWallet = new Wallet(_authorId);
        _buyerWallet.Deposit(Guid.NewGuid(), 150);
    }

    [Fact]
    public void Safe_purchase_pays_the_minimum_price_to_the_author_reserves_the_rest_and_removes_the_tour_from_the_cart()
    {
        var cart = new ShoppingCart(_buyerWallet.UserId);
        cart.AddItem(_tourId, "Tour", 100, null, _authorId);

        var purchase = Buy(100, cart: cart);

        purchase.Outcome.Should().BeNull();
        _authorWallet.Balance().Should().Be(30);
        _buyerWallet.Balance().Should().Be(120);
        _buyerWallet.AvailableBalance().Should().Be(50);
        cart.Items.Should().BeEmpty();
    }

    [Fact]
    public void Safe_purchase_is_rejected_when_the_available_balance_does_not_cover_the_full_price()
    {
        var buy = () => Buy(151);

        buy.Should().Throw<DomainException>();
        ShouldLeaveWalletsUnchanged();
    }

    [Fact]
    public void Safe_purchase_is_rejected_while_the_tour_is_on_a_discount()
    {
        var discount = new Discount(
            _authorId,
            [_tourId],
            [new DiscountedProduct(_tourId, DiscountedProductKind.Tour, "Tour")],
            20,
            new DiscountPeriod(_now, _now.AddDays(2)),
            _now);

        var buy = () => Buy(100, activeDiscount: discount);

        buy.Should().Throw<DomainException>();
        ShouldLeaveWalletsUnchanged();
    }

    [Fact]
    public void Safe_purchase_is_rejected_when_the_tourist_has_already_used_it_for_the_tour()
    {
        var earlierPurchase = new SafePurchase(_buyerWallet.UserId, _tourId, _authorId, 100, _now.AddDays(-3));
        earlierPurchase.Abandon(0, _now.AddDays(-2));

        var buy = () => Buy(100, earlierPurchase: earlierPurchase);

        buy.Should().Throw<DomainException>();
        ShouldLeaveWalletsUnchanged();
    }

    [Theory]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void Safe_purchase_is_rejected_when_the_tour_is_not_for_sale_the_option_is_off_or_the_tour_is_already_bought(bool isForSale, bool isEnabled, bool isBought)
    {
        var buy = () => Buy(100, isForSale: isForSale, isEnabled: isEnabled, isBought: isBought);

        buy.Should().Throw<DomainException>();
        ShouldLeaveWalletsUnchanged();
    }

    [Fact]
    public void Author_cannot_safely_buy_his_own_tour()
    {
        var option = new SafePurchaseOption(_tourId, _authorId);
        option.TurnOn(_authorId, true);
        _authorWallet.Deposit(Guid.NewGuid(), 100);

        var buy = () => _checkout.Buy(_tourId, _authorId, 100, true, option, null, [], null, _authorWallet, _authorWallet, null, _now);

        buy.Should().Throw<DomainException>();
        _authorWallet.AvailableBalance().Should().Be(100);
    }

    [Theory]
    [InlineData(0, 30, 70)]
    [InlineData(0.5, 65, 35)]
    [InlineData(1, 100, 0)]
    public void Conclusion_returns_the_exact_rest_to_the_tourist_and_pays_the_exact_difference_to_the_author(double completedShare, int expectedPaid, int expectedRefund)
    {
        var purchase = Buy(100);
        var availableBefore = _buyerWallet.AvailableBalance();
        var concludedAt = purchase.Deadline;
        purchase.Conclude((decimal)completedShare, concludedAt);

        _checkout.Settle(purchase, _buyerWallet, _authorWallet, concludedAt);

        _authorWallet.Balance().Should().Be(expectedPaid);
        _buyerWallet.Balance().Should().Be(150 - expectedPaid);
        _buyerWallet.AvailableBalance().Should().Be(availableBefore + expectedRefund);
        _buyerWallet.Reservations.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0.5, false)]
    [InlineData(1, true)]
    public void Only_a_fully_completed_tour_is_kept_for_good(double completedShare, bool expectedToken)
    {
        var purchase = Buy(100);
        purchase.Conclude((decimal)completedShare, purchase.Deadline);

        var token = _checkout.Settle(purchase, _buyerWallet, _authorWallet, purchase.Deadline);

        (token is not null).Should().Be(expectedToken);
    }

    private SafePurchase Buy(
        int price,
        bool isForSale = true,
        bool isEnabled = true,
        bool isBought = false,
        Discount? activeDiscount = null,
        SafePurchase? earlierPurchase = null,
        ShoppingCart? cart = null)
    {
        var option = new SafePurchaseOption(_tourId, _authorId);
        if (isEnabled)
        {
            option.TurnOn(_authorId, true);
        }
        var boughtEntityIds = isBought ? new List<Guid> { _tourId } : new List<Guid>();

        return _checkout.Buy(_tourId, _authorId, price, isForSale, option, activeDiscount, boughtEntityIds, earlierPurchase, _buyerWallet, _authorWallet, cart, _now);
    }

    private void ShouldLeaveWalletsUnchanged()
    {
        _buyerWallet.Balance().Should().Be(150);
        _buyerWallet.AvailableBalance().Should().Be(150);
        _authorWallet.Balance().Should().Be(0);
    }
}
