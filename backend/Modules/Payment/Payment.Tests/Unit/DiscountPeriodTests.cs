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
}
