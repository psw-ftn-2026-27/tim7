namespace Shared.Domain.Emails;

// The subject and body of an e-mail after the template's placeholders were filled.
public sealed record ComposedEmail(string Subject, string Body);
