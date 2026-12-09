using FluentAssertions;
using Shared.Domain.Emails;
using Shared.Domain.Exceptions;
using Xunit;

namespace Shared.UnitTests.Emails;

public class OutgoingEmailTests
{
    [Fact]
    public void Sent_email_cannot_be_sent_again()
    {
        var email = new OutgoingEmail("clan@explorer.dev", new ComposedEmail("Naslov", "Tekst"));
        email.MarkSent(DateTime.UtcNow);

        var sendingAgain = () => email.MarkSent(DateTime.UtcNow);

        sendingAgain.Should().Throw<DomainException>();
    }
}
