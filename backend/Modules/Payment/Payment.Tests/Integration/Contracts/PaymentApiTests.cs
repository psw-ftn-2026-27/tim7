using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Payment.Contracts;
using Payment.Tests.Integration.Seeds;
using Xunit;

namespace Payment.Tests.Integration.Contracts;

public class PaymentApiTests : BaseIntegrationTest
{
    public PaymentApiTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tour_is_available_while_its_safe_purchase_is_ongoing()
    {
        using var scope = Factory.Services.CreateScope();
        var paymentApi = scope.ServiceProvider.GetRequiredService<IPaymentApi>();
        var purchase = SafePurchaseSeed.ExplorerOngoingPurchase;

        var hasPurchased = await paymentApi.HasPurchasedAsync(purchase.BuyerId, purchase.TourId);

        hasPurchased.Should().BeTrue();
    }

    [Fact]
    public async Task Tour_is_not_available_after_its_safe_purchase_is_abandoned()
    {
        using var scope = Factory.Services.CreateScope();
        var paymentApi = scope.ServiceProvider.GetRequiredService<IPaymentApi>();
        var purchase = SafePurchaseSeed.ExplorerAbandonedPurchase;

        var hasPurchased = await paymentApi.HasPurchasedAsync(purchase.BuyerId, purchase.TourId);

        hasPurchased.Should().BeFalse();
    }

    [Fact]
    public async Task Purchased_tours_include_the_ongoing_safe_purchase_and_leave_out_the_abandoned_one()
    {
        using var scope = Factory.Services.CreateScope();
        var paymentApi = scope.ServiceProvider.GetRequiredService<IPaymentApi>();

        var entityIds = await paymentApi.GetPurchasedEntityIdsAsync(SafePurchaseSeed.ExplorerOngoingPurchase.BuyerId);

        entityIds.Should().Contain(SafePurchaseSeed.ExplorerOngoingPurchase.TourId);
        entityIds.Should().NotContain(SafePurchaseSeed.ExplorerAbandonedPurchase.TourId);
    }
}
