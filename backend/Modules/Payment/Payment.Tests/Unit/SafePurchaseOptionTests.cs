using FluentAssertions;
using Payment.Domain.SafePurchases;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class SafePurchaseOptionTests
{
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Safe_purchase_cannot_be_turned_on_by_another_user_or_for_a_tour_that_is_not_for_sale(bool isAuthor, bool isForSale)
    {
        var option = new SafePurchaseOption(Guid.NewGuid(), Guid.NewGuid());
        var userId = isAuthor ? option.AuthorId : Guid.NewGuid();

        var turnOn = () => option.TurnOn(userId, isForSale);

        turnOn.Should().Throw<DomainException>();
        option.IsEnabled.Should().BeFalse();
    }
}
