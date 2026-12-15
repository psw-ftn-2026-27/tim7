using FluentAssertions;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class DiscountPeriodTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(14 * 24 + 1)]
    public void Period_longer_than_fourteen_days_or_not_ending_after_its_start_is_rejected(int lengthInHours)
    {
        var start = DateTime.UtcNow.AddDays(1);

        var create = () => new DiscountPeriod(start, start.AddHours(lengthInHours));

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Preceding_period_is_as_long_as_the_period_and_ends_when_it_starts()
    {
        var start = DateTime.UtcNow.AddDays(1);
        var period = new DiscountPeriod(start, start.AddDays(3).AddHours(5));

        var preceding = period.Preceding();

        preceding.End.Should().Be(period.Start);
        (preceding.End - preceding.Start).Should().Be(period.End - period.Start);
    }
}
