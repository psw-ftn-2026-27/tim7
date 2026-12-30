using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourExecutionTracking;
using Exploration.Application.Tours;
using Exploration.Contracts;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Social.Application.TourBlogPreparation;
using Social.Domain.Blogs;
using Social.Domain.PreparedTourBlogs;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TourBlogPreparation;

public class TourBlogPreparationCommandTests : BaseIntegrationTest
{
    private const string BaseUrl = "/api/social/tour-blogs";

    public TourBlogPreparationCommandTests(SocialApiFactory factory) : base(factory) { }

    public static IEnumerable<object[]> Commands()
    {
        var preparedBlog = PreparedTourBlogSeed.ExplorersWaitingFortressWalkWithOneImageAndOneSentence;
        var blogUrl = $"{BaseUrl}/{preparedBlog.TourExecutionId}";
        var sectionUrl = $"{blogUrl}/sections/{preparedBlog.Sections[0].KeyPointId}";

        yield return [HttpMethod.Put.Method, $"{blogUrl}/title"];
        yield return [HttpMethod.Post.Method, $"{blogUrl}/images"];
        yield return [HttpMethod.Post.Method, $"{blogUrl}/images/place"];
        yield return [HttpMethod.Post.Method, $"{blogUrl}/images/unplace"];
        yield return [HttpMethod.Put.Method, $"{sectionUrl}/sentence"];
        yield return [HttpMethod.Delete.Method, sectionUrl];
        yield return [HttpMethod.Post.Method, $"{blogUrl}/publish"];
    }

    // Exploration's test seeds are not available here, so the explorer walks its free demo tour through
    // Exploration's own service. The demo tour has two key points, and one position check completes one of them.
    private async Task<CompletedTourExecutionDto> CompleteDemoTourAsync(Guid explorerId)
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var trackingService = scope.ServiceProvider.GetRequiredService<TourExecutionTrackingService>();
        var tours = await explorationApi.GetPublishedToursAsync("Petrovaradinskom tvrđavom", 1, 1);

        await trackingService.StartTourAsync(explorerId, new StartTourDto(tours.Items.Single().TourId, new LocationDto(45.2524, 19.8622)));
        await trackingService.CheckPositionAsync(explorerId, new LocationDto(45.2524, 19.8622));
        await trackingService.CheckPositionAsync(explorerId, new LocationDto(45.2532, 19.8614));

        var completed = await explorationApi.GetCompletedTourExecutionsAsync(explorerId);
        return completed.Single();
    }

    [Fact]
    public async Task First_change_creates_the_prepared_blog_of_a_completed_tour()
    {
        var explorerId = Guid.NewGuid();
        var client = Factory.CreateClientFor(explorerId, "explorer");
        var execution = await CompleteDemoTourAsync(explorerId);
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var preparedBlogCountBefore = arrangeContext.PreparedTourBlogs.Count();

        var response = await client.PutAsJsonAsync($"{BaseUrl}/{execution.TourExecutionId}/title", new RenameTourBlogDto("Moj dan na tvrđavi"));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.PreparedTourBlogs.Count().Should().Be(preparedBlogCountBefore + 1);
        var stored = assertContext.PreparedTourBlogs.Single(blog => blog.TourExecutionId == execution.TourExecutionId);
        stored.AuthorId.Should().Be(explorerId);
        stored.TourId.Should().Be(execution.TourId);
        stored.Title.Should().Be("Moj dan na tvrđavi");
        stored.Status.Should().Be(PreparedTourBlogStatus.Waiting);
        stored.Sections.Select(section => section.KeyPointName).Should().Equal("Gornji plato", "Sahat kula");
    }

    [Fact]
    public async Task Next_change_changes_the_same_prepared_blog()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var preparedBlog = PreparedTourBlogSeed.ExplorersWaitingFortressWalkWithOneImageAndOneSentence;
        var galleries = preparedBlog.Sections[2];
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var preparedBlogCountBefore = arrangeContext.PreparedTourBlogs.Count();

        var response = await client.PutAsJsonAsync(
            $"{BaseUrl}/{preparedBlog.TourExecutionId}/sections/{galleries.KeyPointId}/sentence", new WriteSentenceDto("Hladno i leti."));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.PreparedTourBlogs.Count().Should().Be(preparedBlogCountBefore);
        var stored = assertContext.PreparedTourBlogs.Single(blog => blog.Id == preparedBlog.Id);
        stored.Sections.Select(section => section.Sentence).Should().Equal(null, "Kazaljke sata su obrnute.", "Hladno i leti.");
    }

    [Fact]
    public async Task Explorer_publishes_the_prepared_blog_so_it_is_among_the_published_blogs_and_no_longer_waits()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var preparedBlog = PreparedTourBlogSeed.ExplorersWaitingFortressWalkWithOneImageAndOneSentence;
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var blogCountBefore = arrangeContext.Blogs.Count();

        var response = await client.PostAsync($"{BaseUrl}/{preparedBlog.TourExecutionId}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var blogId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Blogs.Count().Should().Be(blogCountBefore + 1);
        var blog = assertContext.Blogs.Single(blog => blog.Id == blogId);
        blog.AuthorId.Should().Be(WellKnownUsers.Explorer);
        blog.Status.Should().Be(BlogStatus.Published);
        blog.Title.Should().Be(preparedBlog.Title);
        blog.TourId.Should().Be(preparedBlog.TourId);
        blog.Sections.Select(section => section.KeyPointName).Should().Equal("Gornji plato", "Sahat kula", "Podzemne galerije");
        blog.Sections[0].Images.Should().Equal("https://example.com/plato.jpg");
        blog.Sections[1].Sentence.Should().Be("Kazaljke sata su obrnute.");
        var stored = assertContext.PreparedTourBlogs.Single(stored => stored.Id == preparedBlog.Id);
        stored.Status.Should().Be(PreparedTourBlogStatus.Published);
    }

    [Fact]
    public async Task Explorer_cannot_change_another_explorers_prepared_blog()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var preparedBlog = PreparedTourBlogSeed.ExplorersWaitingFortressWalkWithOneImageAndOneSentence;

        var response = await client.PutAsJsonAsync($"{BaseUrl}/{preparedBlog.TourExecutionId}/title", new RenameTourBlogDto("Tuđa izmena"));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.PreparedTourBlogs.Single(blog => blog.TourExecutionId == preparedBlog.TourExecutionId);
        stored.AuthorId.Should().Be(WellKnownUsers.Explorer);
        stored.Title.Should().Be(preparedBlog.Title);
    }

    [Theory]
    [MemberData(nameof(Commands))]
    public async Task Anonymous_user_cannot_prepare_or_publish_a_tour_blog(string method, string url)
    {
        var client = Factory.CreateClient();

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [MemberData(nameof(Commands))]
    public async Task Administrator_cannot_prepare_or_publish_a_tour_blog(string method, string url)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
