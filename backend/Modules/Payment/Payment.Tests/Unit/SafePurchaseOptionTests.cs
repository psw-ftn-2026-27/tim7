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
    [Fact]
    public void Author_turns_on_safe_purchase_for_a_tour_that_is_for_sale()
    {
        var option = new SafePurchaseOption(Guid.NewGuid(), Guid.NewGuid());

        option.TurnOn(option.AuthorId, true);

        option.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public void Author_turns_off_safe_purchase_for_a_tour_that_is_for_sale()
    {
        var option = TurnedOnOption();

        option.TurnOff(option.AuthorId, true);

        option.IsEnabled.Should().BeFalse();
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Safe_purchase_cannot_be_turned_off_by_another_user_or_for_a_tour_that_is_not_for_sale(bool isAuthor, bool isForSale)
    {
        var option = TurnedOnOption();
        var userId = isAuthor ? option.AuthorId : Guid.NewGuid();

        var turnOff = () => option.TurnOff(userId, isForSale);

        turnOff.Should().Throw<DomainException>();
        option.IsEnabled.Should().BeTrue();
    }

    private static SafePurchaseOption TurnedOnOption()
    {
        var option = new SafePurchaseOption(Guid.NewGuid(), Guid.NewGuid());
        option.TurnOn(option.AuthorId, true);
        return option;
    }
}
