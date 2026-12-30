using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Shared.Domain.Emails;

namespace Shared.Infrastructure.Emails;

// The only place that talks to the mail server. In development the server is Mailpit (P5).
internal sealed class SmtpEmailClient
{
    private readonly IConfiguration _configuration;

    public SmtpEmailClient(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // The settings are read when sending, not in the constructor: the jobs runner creates every
    // job handler for every job, so a blank setting must not break jobs that send no e-mail.
    public async Task SendAsync(OutgoingEmail email)
    {
        var smtp = _configuration.GetSection("Smtp");
        using var client = new SmtpClient(smtp["Host"], int.Parse(smtp["Port"]!));
        client.EnableSsl = smtp.GetValue<bool>("EnableSsl");

        // Mailpit accepts mail without signing in, so development has no user name.
        if (!string.IsNullOrWhiteSpace(smtp["Username"]))
        {
            client.Credentials = new NetworkCredential(smtp["Username"], smtp["Password"]);
        }

        using var message = new MailMessage(smtp["Sender"]!, email.Recipient, email.Subject, email.Body);

        await client.SendMailAsync(message);
    }
}
