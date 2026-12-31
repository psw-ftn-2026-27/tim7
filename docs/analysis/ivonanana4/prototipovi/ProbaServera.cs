// Prototip iz analize, nije deo projekta. Naziv testa je oznaka kvara koji hvata (vidi analiza-testova-bloga.md).
using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourExecutionTracking;
using Exploration.Application.Tours;
using Exploration.Contracts;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.Images;
using Shared.Tests;
using Social.Application.Blogs;
using Social.Application.TourBlogPreparation;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.Proba;

public class ProbaServera : BaseIntegrationTest
{
    private const string BaseUrl = "/api/social/tour-blogs";

    public ProbaServera(SocialApiFactory factory) : base(factory) { }

    private async Task<(HttpClient Client, Guid ExecutionId)> CompleteDemoTourAsync()
    {
        var explorerId = Guid.NewGuid();
        using var scope = Factory.Services.CreateScope();
        var api = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tracking = scope.ServiceProvider.GetRequiredService<TourExecutionTrackingService>();
        var tours = await api.GetPublishedToursAsync("Petrovaradinskom tvrđavom", 1, 1);
        await tracking.StartTourAsync(explorerId, new StartTourDto(tours.Items.Single().TourId, new LocationDto(45.2524, 19.8622)));
        await tracking.CheckPositionAsync(explorerId, new LocationDto(45.2524, 19.8622));
        await tracking.CheckPositionAsync(explorerId, new LocationDto(45.2532, 19.8614));
        var completed = await api.GetCompletedTourExecutionsAsync(explorerId);
        return (Factory.CreateClientFor(explorerId, "explorer"), completed.Single().TourExecutionId);
    }

    private async Task<List<Guid>> WaitingAsync(HttpClient client)
    {
        var waiting = await client.GetFromJsonAsync<List<WaitingTourBlogDto>>($"{BaseUrl}/waiting", JsonOptions);
        return waiting!.Select(blog => blog.TourExecutionId).ToList();
    }

    // Podatak da tačka nije javna prelazi iz ture u blog.
    [Fact]
    public async Task K20()
    {
        var (client, executionId) = await CompleteDemoTourAsync();
        await client.PutAsJsonAsync($"{BaseUrl}/{executionId}/title", new RenameTourBlogDto("Naslov"));
        using var context = Factory.CreateContext<SocialDbContext>();
        var stored = context.PreparedTourBlogs.Single(blog => blog.TourExecutionId == executionId);
        stored.Sections.Should().Contain(section => !section.IsPublic);
    }

    // Objavljen blog više nije na spisku blogova koji čekaju.
    [Fact]
    public async Task K22()
    {
        var (client, executionId) = await CompleteDemoTourAsync();
        (await WaitingAsync(client)).Should().Contain(executionId);
        await client.PutAsJsonAsync($"{BaseUrl}/{executionId}/title", new RenameTourBlogDto("Naslov"));
        using var context = Factory.CreateContext<SocialDbContext>();
        var keyPointId = context.PreparedTourBlogs.Single(blog => blog.TourExecutionId == executionId).Sections[0].KeyPointId;
        await client.PutAsJsonAsync($"{BaseUrl}/{executionId}/sections/{keyPointId}/sentence", new WriteSentenceDto("Lepo."));
        (await client.PostAsync($"{BaseUrl}/{executionId}/publish", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await WaitingAsync(client)).Should().NotContain(executionId);
    }

    // Blog posle prve izmene ostaje na spisku.
    [Fact]
    public async Task K23()
    {
        var (client, executionId) = await CompleteDemoTourAsync();
        await client.PutAsJsonAsync($"{BaseUrl}/{executionId}/title", new RenameTourBlogDto("Naslov"));
        (await WaitingAsync(client)).Should().Contain(executionId);
    }

    // Pripremljen blog ima obiđene tačke i pre prve izmene.
    [Fact]
    public async Task K24()
    {
        var (client, executionId) = await CompleteDemoTourAsync();
        var prepared = await client.GetFromJsonAsync<PreparedTourBlogDto>($"{BaseUrl}/{executionId}", JsonOptions);
        prepared!.Sections.Should().HaveCount(2);
    }

    // Tačke pripremljenog bloga su redom kao na turi.
    [Fact]
    public async Task K25()
    {
        var seed = PreparedTourBlogSeed.ExplorersWaitingFortressWalkWithOneImageAndOneSentence;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var text = await client.GetStringAsync($"{BaseUrl}/{seed.TourExecutionId}");
        text.IndexOf("Gornji plato", StringComparison.Ordinal).Should().BeLessThan(text.IndexOf("Podzemne galerije", StringComparison.Ordinal));
    }

    // Blog nastao pre odeljaka i dalje može da se pročita.
    [Fact]
    public async Task K27()
    {
        var blogId = BlogSeed.ExplorersPublishedFortressTourWithNonPublicClockTower.Id;
        using var context = Factory.CreateContext<SocialDbContext>();
        await context.Database.ExecuteSqlAsync($"UPDATE social.\"Blogs\" SET \"Sections\" = NULL WHERE \"Id\" = {blogId}");
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var response = await client.GetAsync($"/api/social/blogs/{blogId}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // Čišćenje ne briše sliku koja je na tački pripremljenog bloga.
    [Fact]
    public async Task K28()
    {
        // Slika koju nema nijedan drugi blog u početnim podacima.
        const string image = "https://example.com/nerasporedjena.jpg";
        var seed = PreparedTourBlogSeed.ExplorersWaitingFortressWalkWithOneImageAndOneSentence;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var placing = await client.PostAsJsonAsync($"{BaseUrl}/{seed.TourExecutionId}/images/place", new PlaceImageDto(image, seed.Sections[2].KeyPointId, 0));
        placing.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using var scope = Factory.Services.CreateScope();
        var usage = scope.ServiceProvider.GetServices<IImageUsage>().Single(usage => usage.Module == "social");
        (await usage.GetUsedAddressesAsync()).Should().Contain(image);
    }
}
