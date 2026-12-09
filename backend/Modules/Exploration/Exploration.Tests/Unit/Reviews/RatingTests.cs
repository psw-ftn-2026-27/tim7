using Exploration.Domain.Reviews;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.Reviews;

public class RatingTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Rating_outside_one_to_five_is_rejected(int value)
    {
        var creation = () => new Rating(value);

        creation.Should().Throw<DomainException>();
    }
}
