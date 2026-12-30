using FluentAssertions;
using Payment.Domain.Discounts;
using Payment.Domain.Sales;
using Payment.Domain.Tokens;
using Payment.Domain.Wallets;
using Xunit;

namespace Payment.Tests.Unit;

public class SalesCalculatorTests
{
    // Wednesday to Tuesday, so the period cuts its first and its last week.
    private static readonly SalesPeriod Period = new(new DateOnly(2026, 11, 4), new DateOnly(2026, 11, 24));
    private static readonly DateTime FirstMoment = new(2026, 11, 4, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime LastMoment = new(2026, 11, 24, 23, 59, 59, DateTimeKind.Utc);

    private readonly SalesCalculator _calculator = new();
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly Guid _tourId = Guid.NewGuid();

    [Fact]
    public void Sales_on_the_first_and_the_last_day_count_in_the_revenue_and_the_average_and_sales_outside_the_period_do_not()
    {
        var wallet = new Wallet(_authorId);
        wallet.Earn(_tourId, 1000, FirstMoment.AddSeconds(-1));
        wallet.Earn(_tourId, 30, FirstMoment);
        wallet.Earn(_tourId, 45, LastMoment);
        wallet.Earn(_tourId, 1000, LastMoment.AddSeconds(1));

        var report = _calculator.Calculate(Period, null, [_tourId], wallet.Transactions, [], []);

        report.SaleCount.Should().Be(2);
        report.Revenue.Should().Be(75);
        report.AveragePrice.Should().Be(37.5m);
    }

    [Fact]
    public void Buyer_with_several_purchases_in_the_period_is_counted_once()
    {
        var secondTourId = Guid.NewGuid();
        var buyerId = Guid.NewGuid();
        var tokens = new List<PurchaseToken>
        {
            new(buyerId, _tourId, 30, FirstMoment),
            new(buyerId, secondTourId, 30, LastMoment),
            new(Guid.NewGuid(), _tourId, 30, LastMoment),
            new(Guid.NewGuid(), _tourId, 30, LastMoment.AddSeconds(1))
        };

        var report = _calculator.Calculate(Period, null, [_tourId, secondTourId], [], tokens, []);

        report.BuyerCount.Should().Be(2);
    }

    [Fact]
    public void Only_a_purchase_of_a_discounted_tour_during_its_discount_counts_in_the_discount_share()
    {
        var otherTourId = Guid.NewGuid();
        var discountStart = FirstMoment.AddDays(5);
        var discountEnd = discountStart.AddDays(3);
        var discount = DiscountOnTour(new DiscountPeriod(discountStart, discountEnd));
        var wallet = new Wallet(_authorId);
        wallet.Earn(_tourId, 30, discountStart.AddSeconds(-1));
        wallet.Earn(_tourId, 24, discountStart);
        wallet.Earn(_tourId, 30, discountEnd);
        wallet.Earn(otherTourId, 30, discountStart);

        var report = _calculator.Calculate(Period, null, [_tourId, otherTourId], wallet.Transactions, [], [discount]);

        report.DiscountShare.Should().Be(25);
    }

    [Fact]
    public void Weeks_run_from_Monday_to_Sunday_inside_the_period_and_a_week_without_sales_has_no_revenue()
    {
        var wallet = new Wallet(_authorId);
        wallet.Earn(_tourId, 10, new DateTime(2026, 11, 8, 23, 59, 59, DateTimeKind.Utc));
        wallet.Earn(_tourId, 20, new DateTime(2026, 11, 9, 0, 0, 0, DateTimeKind.Utc));
        wallet.Earn(_tourId, 40, LastMoment);

        var report = _calculator.Calculate(Period, null, [_tourId], wallet.Transactions, [], []);

        report.WeeklyRevenues.Should().Equal(
            new WeeklyRevenue(new SalesPeriod(new DateOnly(2026, 11, 4), new DateOnly(2026, 11, 8)), 10),
            new WeeklyRevenue(new SalesPeriod(new DateOnly(2026, 11, 9), new DateOnly(2026, 11, 15)), 20),
            new WeeklyRevenue(new SalesPeriod(new DateOnly(2026, 11, 16), new DateOnly(2026, 11, 22)), 0),
            new WeeklyRevenue(new SalesPeriod(new DateOnly(2026, 11, 23), new DateOnly(2026, 11, 24)), 40));
        report.WeeklyRevenues.Sum(weekly => weekly.Revenue).Should().Be(report.Revenue);
    }

    [Fact]
    public void Period_without_sales_has_zeros_and_neither_an_average_nor_a_discount_share()
    {
        var report = _calculator.Calculate(Period, null, [_tourId], [], [], []);

        report.SaleCount.Should().Be(0);
        report.Revenue.Should().Be(0);
        report.BuyerCount.Should().Be(0);
        report.AveragePrice.Should().BeNull();
        report.DiscountShare.Should().BeNull();
    }

    private Discount DiscountOnTour(DiscountPeriod period)
    {
        return new Discount(
            _authorId,
            [_tourId],
            [new DiscountedProduct(_tourId, DiscountedProductKind.Tour, "Petrovaradin Fortress")],
            20,
            period,
            period.Start.AddDays(-1));
    }
}
