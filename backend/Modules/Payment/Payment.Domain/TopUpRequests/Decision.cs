using Shared.Domain.Exceptions;

namespace Payment.Domain.TopUpRequests;

public sealed record Decision
{
    public Guid AdministratorId { get; private init; }
    public DateTime DecidedAt { get; private init; }
    public string? RejectionReason { get; private init; }
    public Guid? DepositId { get; private init; }

    private Decision() { }

    // An approval keeps the deposit that was made from the request.
    public Decision(Guid administratorId, Guid depositId, DateTime now)
    {
        AdministratorId = administratorId;
        DecidedAt = now;
        DepositId = depositId;
    }

    // A rejection keeps the reason, which the user sees next to the request.
    public Decision(Guid administratorId, string reason, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("A rejection requires a reason.");
        }

        AdministratorId = administratorId;
        DecidedAt = now;
        RejectionReason = reason;
    }
}
