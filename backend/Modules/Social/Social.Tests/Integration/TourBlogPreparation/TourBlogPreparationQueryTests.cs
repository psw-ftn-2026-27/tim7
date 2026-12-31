using System.Net;
using FluentAssertions;
using Shared.Tests;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TourBlogPreparation;

public class TourBlogPreparationQueryTests : BaseIntegrationTest
{
    public TourBlogPreparationQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_cannot_see_another_explorers_prepared_blog()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var preparedBlog = PreparedTourBlogSeed.ExplorersWaitingFortressWalkWithOneImageAndOneSentence;

        var response = await client.GetAsync($"/api/social/tour-blogs/{preparedBlog.TourExecutionId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
