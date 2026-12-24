using Payment.Domain.TopUpRequests;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Approval;

public sealed class TopUpApproval
{
    // Everything is checked before anything changes, so a rejected approval leaves the wallet and the request as they were.
    public void Approve(TopUpRequest request, Wallet wallet, Guid administratorId, DateTime now)
    {
        if (wallet.UserId != request.UserId)
        {
            throw new DomainException("The wallet does not belong to the user who sent the request.");
        }
        if (request.Status != TopUpRequestStatus.Pending)
        {
            throw new DomainException("Only a pending request can be approved.");
        }

        var depositId = wallet.Deposit(administratorId, request.Amount);
        request.Approve(administratorId, depositId, now);
    }
}
