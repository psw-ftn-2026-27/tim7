using System.Net;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Shared.IntegrationTests.Emails;

public class DemoEmailsCommandTests : BaseIntegrationTest
{
    private const string Url =
        "/api/platform/emails/demo?recipient=clan@explorer.dev&teamName=Vukovi&gatheringAt=subota";

    public DemoEmailsCommandTests(SharedApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Anonymous_user_cannot_send_the_demo_email()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(Url, null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_send_the_demo_email()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync(Url, null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
