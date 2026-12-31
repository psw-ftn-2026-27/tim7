using Exploration.Domain.LocationSearches;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class QueryPeriodTests
{
    [Fact]
    public void Period_is_rejected_when_its_end_is_before_its_start()
    {
        var creation = () => new QueryPeriod(new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 9, 0, 0, 0, DateTimeKind.Utc));

        creation.Should().Throw<DomainException>();
    }
}
