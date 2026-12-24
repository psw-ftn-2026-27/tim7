using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.TopUpRequests;

public sealed class TopUpRequest : AggregateRoot
{
    public Guid UserId { get; private set; }
    public int Amount { get; private set; }
    public RequestedTour? RequestedTour { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public TopUpRequestStatus Status { get; private set; }
    public Decision? Decision { get; private set; }

    private TopUpRequest() { }

    // The requested tour is null when the request is sent from the wallet instead of a tour offer.
    public TopUpRequest(Guid userId, int amount, RequestedTour? requestedTour, DateTime now) : base(Guid.NewGuid())
    {
        if (amount <= 0)
        {
            throw new DomainException("The requested amount must be greater than zero.");
        }

        UserId = userId;
        Amount = amount;
        RequestedTour = requestedTour;
        CreatedAt = now;
        Status = TopUpRequestStatus.Pending;
    }

    public void Withdraw(Guid userId)
    {
        if (userId != UserId)
        {
            throw new DomainException("Only the user who sent the request can withdraw it.");
        }
        if (Status != TopUpRequestStatus.Pending)
        {
            throw new DomainException("Only a pending request can be withdrawn.");
        }

        Status = TopUpRequestStatus.Withdrawn;
    }

    public void Approve(Guid administratorId, Guid depositId, DateTime now)
    {
        if (Status != TopUpRequestStatus.Pending)
        {
            throw new DomainException("Only a pending request can be approved.");
        }

        Decision = new Decision(administratorId, depositId, now);
        Status = TopUpRequestStatus.Approved;
    }

    public void Reject(Guid administratorId, string reason, DateTime now)
    {
        if (Status != TopUpRequestStatus.Pending)
        {
            throw new DomainException("Only a pending request can be rejected.");
        }

        Decision = new Decision(administratorId, reason, now);
        Status = TopUpRequestStatus.Rejected;
    }
}
