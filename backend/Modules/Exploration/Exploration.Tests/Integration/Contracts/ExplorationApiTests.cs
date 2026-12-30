using Exploration.Contracts;
using Exploration.Domain.Tours;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.Contracts;

public class ExplorationApiTests : BaseIntegrationTest
{
    public ExplorationApiTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Sale_data_of_a_published_paid_tour_carries_its_identity_price_and_published_flag()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tour = TourSeed.PublishedVineyards;

        var forSale = await explorationApi.GetTourForSaleAsync(tour.Id);

        forSale.Should().Be(new TourForSaleDto(tour.Id, tour.Name, tour.AuthorId, tour.Price!.IsFree, tour.Price.Amount, true));
    }

    [Fact]
    public async Task Archived_tour_keeps_its_price_in_sale_data_but_is_not_published()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tour = TourSeed.ArchivedLakeside;

        var forSale = await explorationApi.GetTourForSaleAsync(tour.Id);

        forSale!.IsFree.Should().Be(tour.Price!.IsFree);
        forSale.Amount.Should().Be(tour.Price.Amount);
        forSale.IsPublished.Should().BeFalse();
    }

    [Fact]
    public async Task Draft_in_sale_data_has_no_free_flag_no_amount_and_is_not_published()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();

        var forSale = await explorationApi.GetTourForSaleAsync(TourSeed.FortressWalk.Id);

        forSale!.IsFree.Should().BeNull();
        forSale.Amount.Should().BeNull();
        forSale.IsPublished.Should().BeFalse();
    }

    [Fact]
    public async Task Tours_for_sale_of_an_author_are_only_their_published_paid_tours()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var expectedIds = TourSeed.All
            .Where(tour => tour.AuthorId == WellKnownUsers.Explorer
                && tour.Status == TourStatus.Published
                && tour.Price is { IsFree: false })
            .Select(tour => tour.Id);

        var forSale = await explorationApi.GetToursForSaleByAuthorAsync(WellKnownUsers.Explorer);

        forSale.Select(tour => tour.TourId).Should().BeEquivalentTo(expectedIds);
    }

    [Fact]
    public async Task Sale_data_of_a_tour_that_does_not_exist_is_empty()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var unknownId = Guid.Parse("00000000-0000-0000-0009-000000000001");

        var forSale = await explorationApi.GetTourForSaleAsync(unknownId);

        forSale.Should().BeNull();
    }

    [Fact]
    public async Task Published_tours_found_by_part_of_the_name_are_only_published_tours_with_that_name()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var expectedIds = TourSeed.All
            .Where(tour => tour.Status == TourStatus.Published && tour.Name.Contains("staza", StringComparison.OrdinalIgnoreCase))
            .Select(tour => tour.Id);

        var tours = await explorationApi.GetPublishedToursAsync("STAZA", 1, 100);

        tours.Items.Select(tour => tour.TourId).Should().BeEquivalentTo(expectedIds);
    }

    [Fact]
    public async Task Published_tours_without_a_name_are_all_published_tours()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var expected = TourSeed.All
            .Where(tour => tour.Status == TourStatus.Published)
            .Select(tour => new TourSummaryDto(tour.Id, tour.Name));

        var tours = await explorationApi.GetPublishedToursAsync(null, 1, 100);

        tours.Items.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Tours_by_ids_carry_their_names_whatever_their_status()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        Tour[] tours = [TourSeed.FortressWalk, TourSeed.PublishedVineyards, TourSeed.ArchivedLakeside];

        var summaries = await explorationApi.GetToursByIdsAsync(tours.Select(tour => tour.Id).ToList());

        summaries.Should().BeEquivalentTo(tours.Select(tour => new TourSummaryDto(tour.Id, tour.Name)));
    }

    [Fact]
    public async Task Tours_by_ids_leave_out_an_id_with_no_tour()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var unknownId = Guid.Parse("00000000-0000-0000-0009-000000000001");

        var summaries = await explorationApi.GetToursByIdsAsync([TourSeed.PublishedVineyards.Id, unknownId]);

        summaries.Select(tour => tour.TourId).Should().BeEquivalentTo([TourSeed.PublishedVineyards.Id]);
    }
    [Fact]
    public async Task Progress_of_a_tourist_comes_from_their_best_session_of_the_tour()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tour = TourSeed.PublishedVineyards;
        var bestSession = TourExecutionSeed.FifthExplorersCompletedExecution;

        var progress = await explorationApi.GetTouristProgressAsync(TourExecutionSeed.FifthExplorer, tour.Id, DateTime.UtcNow);

        progress.Should().Be(new TouristProgressDto(bestSession.KeyPointCompletions.Count, tour.KeyPoints.Count));
    }

    [Fact]
    public async Task Key_points_completed_after_the_given_time_do_not_count_as_progress()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var session = TourExecutionSeed.FourthExplorersActiveExecutionPastTheFirstKeyPoint;
        var beforeTheFirstKeyPoint = session.KeyPointCompletions[0].CompletedAt.AddSeconds(-1);

        var progress = await explorationApi.GetTouristProgressAsync(session.TouristId, session.TourId, beforeTheFirstKeyPoint);

        progress!.CompletedKeyPoints.Should().Be(0);
    }

    [Fact]
    public async Task Tourist_who_never_started_the_tour_has_no_completed_key_points()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tour = TourSeed.PublishedVineyards;

        var progress = await explorationApi.GetTouristProgressAsync(TourExecutionSeed.EighthExplorer, tour.Id, DateTime.UtcNow);

        progress.Should().Be(new TouristProgressDto(0, tour.KeyPoints.Count));
    }

    [Fact]
    public async Task Progress_on_a_tour_that_does_not_exist_is_empty()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var unknownId = Guid.Parse("00000000-0000-0000-0009-000000000001");

        var progress = await explorationApi.GetTouristProgressAsync(TourExecutionSeed.FifthExplorer, unknownId, DateTime.UtcNow);

        progress.Should().BeNull();
    }

    [Fact]
    public async Task Completed_sessions_of_a_tourist_leave_out_the_abandoned_ones()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var tour = TourSeed.PublishedVineyards;
        var session = TourExecutionSeed.FifthExplorersCompletedExecution;

        var completed = await explorationApi.GetCompletedTourExecutionsAsync(TourExecutionSeed.FifthExplorer);

        var only = completed.Should().ContainSingle().Subject;
        only.TourExecutionId.Should().Be(session.Id);
        only.TourId.Should().Be(tour.Id);
        only.TourName.Should().Be(tour.Name);
        // The database keeps microseconds, so the stored time differs from the seeded one by less than that.
        only.CompletedAt.Should().BeCloseTo(session.EndedAt!.Value, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Visited_key_points_follow_the_tour_and_tell_which_of_them_are_public()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var expected = TourSeed.PublishedVineyards.KeyPoints.Select(keyPoint => new VisitedKeyPointDto(
            keyPoint.Id, keyPoint.Order, keyPoint.Name, keyPoint.Location.Latitude, keyPoint.Location.Longitude, keyPoint.IsPublic));

        var visited = await explorationApi.GetVisitedKeyPointsAsync(TourExecutionSeed.FifthExplorersCompletedExecution.Id);

        visited.Should().Equal(expected);
        visited.Select(keyPoint => keyPoint.IsPublic).Should().Equal(true, false);
    }

    [Fact]
    public async Task Key_point_the_tourist_has_not_completed_is_not_among_the_visited_ones()
    {
        using var scope = Factory.Services.CreateScope();
        var explorationApi = scope.ServiceProvider.GetRequiredService<IExplorationApi>();
        var session = TourExecutionSeed.FourthExplorersActiveExecutionPastTheFirstKeyPoint;

        var visited = await explorationApi.GetVisitedKeyPointsAsync(session.Id);

        visited.Select(keyPoint => keyPoint.KeyPointId).Should().Equal(TourSeed.PublishedVineyards.KeyPoints[0].Id);
    }
}
