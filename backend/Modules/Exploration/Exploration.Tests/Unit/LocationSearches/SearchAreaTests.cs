using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class SearchAreaTests
{
    [Fact]
    public void Area_is_rejected_when_its_north_east_corner_is_below_its_south_west_corner()
    {
        var creation = () => new SearchArea(new Location(45.3, 19.8), new Location(45.2, 19.9));

        creation.Should().Throw<DomainException>();
    }
}
