using Shared.Domain.Emails;
using Shared.Infrastructure.Jobs;

namespace Shared.Infrastructure.Emails;

// What a module calls, through its own port, to send an e-mail. The call returns at once;
// the e-mail is sent in the background by the platform's sending job.
public sealed class EmailSender
{
    private readonly EmailsDbContext _context;
    private readonly JobScheduler _jobScheduler;

    internal EmailSender(EmailsDbContext context, JobScheduler jobScheduler)
    {
        _context = context;
        _jobScheduler = jobScheduler;
    }

    // A value the template needs but the data lacks rejects the call here, before anything is stored (P3).
    public async Task SendAsync(string recipient, EmailTemplate template, IReadOnlyDictionary<string, string> data)
    {
        var email = new OutgoingEmail(recipient, template.Compose(data));

        // Scheduled before the e-mail is saved, as a module's command schedules before its SaveChangesAsync:
        // a job left without its e-mail fails visibly, while an e-mail without a job would never be sent.
        await _jobScheduler.ScheduleAsync(EmailJobHandler.JobKind, email.Id.ToString(), DateTime.UtcNow);

        _context.OutgoingEmails.Add(email);
        await _context.SaveChangesAsync();
    }
}
