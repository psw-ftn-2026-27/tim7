using Exploration.Domain.Postcards;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.Postcards;

public class StatisticsPeriodTests
{
    [Fact]
    public void Period_that_starts_after_it_ends_is_rejected()
    {
        var create = () => new StatisticsPeriod(new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 1));

        create.Should().Throw<DomainException>();
    }
}
