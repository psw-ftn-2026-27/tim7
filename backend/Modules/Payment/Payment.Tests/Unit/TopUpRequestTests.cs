using FluentAssertions;
using Payment.Domain.TopUpRequests;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class TopUpRequestTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Request_with_an_amount_that_is_not_positive_is_rejected(int amount)
    {
        var create = () => new TopUpRequest(Guid.NewGuid(), amount, null, DateTime.UtcNow);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void New_request_is_pending_and_keeps_the_tour_it_was_sent_from()
    {
        var tourId = Guid.NewGuid();

        var request = new TopUpRequest(Guid.NewGuid(), 30, new RequestedTour(tourId, "Petrovaradin", 80), DateTime.UtcNow);

        request.Status.Should().Be(TopUpRequestStatus.Pending);
        request.RequestedTour.Should().Be(new RequestedTour(tourId, "Petrovaradin", 80));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void Tour_without_a_price_cannot_be_the_tour_of_a_request(int? price)
    {
        var create = () => new RequestedTour(Guid.NewGuid(), "Petrovaradin", price);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Explorer_cannot_withdraw_a_request_of_another_explorer()
    {
        var request = PendingRequest();

        var withdraw = () => request.Withdraw(Guid.NewGuid());

        withdraw.Should().Throw<DomainException>();
        request.Status.Should().Be(TopUpRequestStatus.Pending);
    }

    [Fact]
    public void Request_that_is_not_pending_cannot_be_withdrawn()
    {
        var request = PendingRequest();
        request.Withdraw(request.UserId);

        var withdrawAgain = () => request.Withdraw(request.UserId);

        withdrawAgain.Should().Throw<DomainException>();
    }

    private static TopUpRequest PendingRequest()
    {
        return new TopUpRequest(Guid.NewGuid(), 30, null, DateTime.UtcNow);
    }
}
