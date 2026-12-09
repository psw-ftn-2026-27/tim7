using System.Net;
using System.Net.Http.Json;
using Exploration.Domain.Reviews;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourReviewing;

public class TourReviewingCommandTests : BaseIntegrationTest
{
    public TourReviewingCommandTests(ExplorationApiFactory factory) : base(factory) { }

    // The smallest content the shared upload reader accepts as a 64 x 48 PNG image.
    private static readonly byte[] PngImage =
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, .."IHDR"u8, 0x00, 0x00, 0x00, 0x40, 0x00, 0x00, 0x00, 0x30];

    private static string MyReviewAddress(Guid tourId)
    {
        return $"/api/exploration/tours/{tourId}/reviews/mine";
    }

    private static MultipartFormDataContent CreateForm(int rating, string comment)
    {
        return new MultipartFormDataContent
        {
            { new StringContent(rating.ToString()), "Rating" },
            { new StringContent(comment), "Comment" }
        };
    }

    private static MultipartFormDataContent CreateFormWithImage(int rating, string comment)
    {
        var form = CreateForm(rating, comment);
        form.Add(new ByteArrayContent(PngImage), "images", "recenzija.png");
        return form;
    }

    [Fact]
    public async Task Tourist_writes_a_review_of_a_free_tour_and_it_is_recorded_with_the_rating_comment_and_completion_percentage()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SixthExplorer, "explorer");
        var tour = TourSeed.PublishedOldTownWalk;
        using var form = CreateFormWithImage(5, "Odlična šetnja.");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var reviewCountBefore = arrangeContext.Reviews.Count();

        var response = await client.PostAsync(MyReviewAddress(tour.Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var reviewId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Reviews.Count().Should().Be(reviewCountBefore + 1);
        var stored = assertContext.Reviews.Single(review => review.Id == reviewId);
        stored.TouristId.Should().Be(TourExecutionSeed.SixthExplorer);
        stored.TourId.Should().Be(tour.Id);
        stored.Rating.Should().Be(new Rating(5));
        stored.Comment.Should().Be("Odlična šetnja.");
        stored.Images.Should().ContainSingle().Which.Should().StartWith("/images/exploration/");
        stored.CompletionPercentage.Should().Be(TourExecutionSeed.SixthExplorersAbandonedExecutionPastTheFirstKeyPointOfTheFreeOldTownWalk.CompletionPercentage);
        stored.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task A_second_review_of_the_same_tour_is_rejected_and_nothing_is_recorded()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SeventhExplorer, "explorer");
        var seeded = ReviewSeed.SeventhExplorersReviewOfTheFreeOldTownWalkWithImages;
        using var form = CreateForm(1, "Druga recenzija.");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var reviewCountBefore = arrangeContext.Reviews.Count();

        var response = await client.PostAsync(MyReviewAddress(seeded.TourId), form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Reviews.Count().Should().Be(reviewCountBefore);
        var stored = assertContext.Reviews.Single(review => review.Id == seeded.Id);
        stored.Rating.Should().Be(seeded.Rating);
        stored.Comment.Should().Be(seeded.Comment);
    }

    [Fact]
    public async Task A_review_of_a_tour_that_does_not_exist_is_rejected_and_nothing_is_recorded()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SixthExplorer, "explorer");
        using var form = CreateForm(5, "Odlična šetnja.");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var reviewCountBefore = arrangeContext.Reviews.Count();

        var response = await client.PostAsync(MyReviewAddress(Guid.NewGuid()), form);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Reviews.Count().Should().Be(reviewCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_write_a_review()
    {
        var client = Factory.CreateClient();
        using var form = CreateForm(5, "Odlična šetnja.");

        var response = await client.PostAsync(MyReviewAddress(TourSeed.PublishedOldTownWalk.Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_write_a_review()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var form = CreateForm(5, "Odlična šetnja.");

        var response = await client.PostAsync(MyReviewAddress(TourSeed.PublishedOldTownWalk.Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Editing_a_review_without_new_images_keeps_its_current_images()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SeventhExplorer, "explorer");
        var seeded = ReviewSeed.SeventhExplorersReviewOfTheFreeOldTownWalkWithImages;
        using var form = CreateForm(2, "Ipak je bilo previše gužve.");

        var response = await client.PutAsync(MyReviewAddress(seeded.TourId), form);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Reviews.Single(review => review.Id == seeded.Id);
        stored.Rating.Should().Be(new Rating(2));
        stored.Comment.Should().Be("Ipak je bilo previše gužve.");
        stored.Images.Should().Equal(seeded.Images);
        stored.UpdatedAt.Should().BeAfter(seeded.UpdatedAt);
    }

    [Fact]
    public async Task Editing_when_the_tourist_has_no_review_of_the_tour_reports_that_it_does_not_exist_and_changes_nothing()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SixthExplorer, "explorer");
        var tour = TourSeed.PublishedOldTownWalk;
        using var form = CreateForm(2, "Izmena nepostojeće recenzije.");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var reviewCountBefore = arrangeContext.Reviews.Count();

        var response = await client.PutAsync(MyReviewAddress(tour.Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Reviews.Count().Should().Be(reviewCountBefore);
        assertContext.Reviews.Should().NotContain(review => review.TouristId == TourExecutionSeed.SixthExplorer);
    }

    [Fact]
    public async Task Editing_a_review_with_an_empty_comment_is_rejected_and_the_review_stays_the_same()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.SeventhExplorer, "explorer");
        var seeded = ReviewSeed.SeventhExplorersReviewOfTheFreeOldTownWalkWithImages;
        using var form = CreateForm(2, " ");

        var response = await client.PutAsync(MyReviewAddress(seeded.TourId), form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Reviews.Single(review => review.Id == seeded.Id);
        stored.Rating.Should().Be(seeded.Rating);
        stored.Comment.Should().Be(seeded.Comment);
    }

    [Fact]
    public async Task Anonymous_user_cannot_edit_a_review()
    {
        var client = Factory.CreateClient();
        using var form = CreateForm(2, "Izmena.");

        var response = await client.PutAsync(MyReviewAddress(TourSeed.PublishedOldTownWalk.Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_edit_a_review()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var form = CreateForm(2, "Izmena.");

        var response = await client.PutAsync(MyReviewAddress(TourSeed.PublishedOldTownWalk.Id), form);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
