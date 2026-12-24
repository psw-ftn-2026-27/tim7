using System.Text.RegularExpressions;
using Shared.Domain.Exceptions;

namespace Shared.Domain.Emails;

// A subject and a body with named placeholders, e.g. "Gathering of {TeamName}". The module that sends
// the e-mail keeps its templates in its own code; the platform only composes and sends.
public sealed record EmailTemplate
{
    private static readonly Regex Placeholder = new(@"\{(\w+)\}");

    public string Subject { get; }
    public string Body { get; }

    public EmailTemplate(string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new DomainException("The e-mail subject template must not be empty.");
        }
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new DomainException("The e-mail body template must not be empty.");
        }

        Subject = subject;
        Body = body;
    }

    // Fills every placeholder with the value of the same name; a placeholder without a value rejects the e-mail (P3).
    public ComposedEmail Compose(IReadOnlyDictionary<string, string> data)
    {
        return new ComposedEmail(Fill(Subject, data), Fill(Body, data));
    }

    private static string Fill(string template, IReadOnlyDictionary<string, string> data)
    {
        return Placeholder.Replace(template, match =>
        {
            var name = match.Groups[1].Value;
            if (!data.TryGetValue(name, out var value))
            {
                throw new DomainException($"The e-mail template needs the value '{name}', which was not given.");
            }

            return value;
        });
    }
}
