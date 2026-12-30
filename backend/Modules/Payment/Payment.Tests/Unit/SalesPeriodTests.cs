using FluentAssertions;
using Payment.Domain.Sales;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class SalesPeriodTests
{
    [Fact]
    public void Period_that_starts_after_it_ends_is_rejected()
    {
        var create = () => new SalesPeriod(new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 1));

        create.Should().Throw<DomainException>();
    }
}
