using Shared.Domain.Exceptions;

namespace Shared.Domain.Emails;

// An e-mail waiting to be sent, or already sent, by the platform's sending job. It keeps the composed
// text, not the template, because composing happens when the module asks. All times are UTC.
public sealed class OutgoingEmail : AggregateRoot
{
    public string Recipient { get; private set; }
    public string Subject { get; private set; }
    public string Body { get; private set; }
    public EmailStatus Status { get; private set; }
    public DateTime? SentAt { get; private set; }

    private OutgoingEmail()
    {
        Recipient = null!;
        Subject = null!;
        Body = null!;
    }

    public OutgoingEmail(string recipient, ComposedEmail composed)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(recipient))
        {
            throw new DomainException("The e-mail recipient must not be empty.");
        }

        Recipient = recipient;
        Subject = composed.Subject;
        Body = composed.Body;
        Status = EmailStatus.Waiting;
    }

    // A retried sending job must not send the same e-mail twice.
    public void MarkSent(DateTime at)
    {
        if (Status == EmailStatus.Sent)
        {
            throw new DomainException("The e-mail has already been sent.");
        }

        Status = EmailStatus.Sent;
        SentAt = at;
    }
}
