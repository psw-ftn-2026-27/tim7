using Microsoft.EntityFrameworkCore;
using Shared.Domain.Emails;
using Shared.Infrastructure.Jobs;

namespace Shared.Infrastructure.Emails;

// The platform's sending job. An exception from the mail server is left to the jobs mechanism, which retries (P1).
internal sealed class EmailJobHandler : IJobHandler
{
    public const string JobKind = "platform-email";

    private readonly EmailsDbContext _context;
    private readonly SmtpEmailClient _smtpClient;

    public EmailJobHandler(EmailsDbContext context, SmtpEmailClient smtpClient)
    {
        _context = context;
        _smtpClient = smtpClient;
    }

    public string Kind => JobKind;

    public async Task HandleAsync(string subjectId)
    {
        var emailId = Guid.Parse(subjectId);
        var email = await _context.OutgoingEmails.SingleOrDefaultAsync(outgoing => outgoing.Id == emailId)
            ?? throw new InvalidOperationException($"The e-mail {subjectId} does not exist.");

        // A retry after the e-mail went out, but before it was marked, must not send it twice.
        if (email.Status == EmailStatus.Sent)
        {
            return;
        }

        await _smtpClient.SendAsync(email);
        email.MarkSent(DateTime.UtcNow);
        await _context.SaveChangesAsync();
    }
}
