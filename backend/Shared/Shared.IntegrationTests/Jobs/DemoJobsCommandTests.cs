using System.Net;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Shared.IntegrationTests.Jobs;

public class DemoJobsCommandTests : BaseIntegrationTest
{
    private const string BaseUrl = "/api/platform/jobs/demo";

    public DemoJobsCommandTests(SharedApiFactory factory) : base(factory) { }

    public static IEnumerable<object[]> Commands()
    {
        yield return [HttpMethod.Post.Method, $"{BaseUrl}/demo-1?runAt=2030-01-01T08:00:00Z"];
        yield return [HttpMethod.Post.Method, $"{BaseUrl}/demo-1/failing?runAt=2030-01-01T08:00:00Z"];
        yield return [HttpMethod.Delete.Method, $"{BaseUrl}/demo-1"];
    }

    [Theory]
    [MemberData(nameof(Commands))]
    public async Task Anonymous_user_cannot_use_the_demo_jobs(string method, string url)
    {
        var client = Factory.CreateClient();

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [MemberData(nameof(Commands))]
    public async Task Explorer_cannot_use_the_demo_jobs(string method, string url)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
