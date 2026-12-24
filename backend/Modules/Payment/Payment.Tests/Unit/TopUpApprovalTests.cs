using FluentAssertions;
using Payment.Domain.Approval;
using Payment.Domain.TopUpRequests;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit;

public class TopUpApprovalTests
{
    private readonly TopUpApproval _approval = new();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _administratorId = Guid.NewGuid();

    [Fact]
    public void Approval_deposits_exactly_the_requested_amount_to_the_wallet()
    {
        var request = new TopUpRequest(_userId, 30, null, DateTime.UtcNow);
        var wallet = new Wallet(_userId);

        _approval.Approve(request, wallet, _administratorId, DateTime.UtcNow);

        wallet.Balance().Should().Be(30);
        request.Decision!.DepositId.Should().Be(wallet.Transactions.Single().Id);
    }

    [Fact]
    public void Approval_rejects_a_wallet_that_does_not_belong_to_the_user_of_the_request()
    {
        var request = new TopUpRequest(_userId, 30, null, DateTime.UtcNow);
        var wallet = new Wallet(Guid.NewGuid());

        var approve = () => _approval.Approve(request, wallet, _administratorId, DateTime.UtcNow);

        approve.Should().Throw<DomainException>();
        wallet.Balance().Should().Be(0);
        request.Status.Should().Be(TopUpRequestStatus.Pending);
    }
}
