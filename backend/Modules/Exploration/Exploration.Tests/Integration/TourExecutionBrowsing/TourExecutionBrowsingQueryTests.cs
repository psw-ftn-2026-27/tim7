using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Exploration.Application.TourExecutionBrowsing;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourExecutionBrowsing;

public class TourExecutionBrowsingQueryTests : BaseIntegrationTest
{
    // The database keeps times to the microsecond, the seeds in memory to the tick.
    private static readonly TimeSpan StoredTimePrecision = TimeSpan.FromMicroseconds(1);

    public TourExecutionBrowsingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_sees_all_of_their_own_sessions_in_every_state_from_the_newest()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.NinthExplorer, "explorer");

        var executions = await client.GetFromJsonAsync<PageResult<TourExecutionSummaryDto>>("/api/exploration/tour-executions", JsonOptions);

        var expected = TourExecutionSeed.All.Where(execution => execution.TouristId == TourExecutionSeed.NinthExplorer).ToList();
        executions!.TotalCount.Should().Be(expected.Count);
        executions.Items.Select(execution => execution.Id).Should().BeEquivalentTo(expected.Select(execution => execution.Id));
        executions.Items.Should().BeInDescendingOrder(execution => execution.StartedAt);
        executions.Items.Select(execution => execution.Status).Should().BeEquivalentTo(
            [TourExecutionStatus.Active, TourExecutionStatus.Abandoned, TourExecutionStatus.Completed]);
        var seeded = TourExecutionSeed.NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk;
        var abandoned = executions.Items.Should().ContainSingle(execution => execution.Id == seeded.Id).Subject;
        abandoned.TourName.Should().Be(TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.Name);
        abandoned.StartedAt.Should().BeCloseTo(seeded.StartedAt, StoredTimePrecision);
        abandoned.CompletionPercentage.Should().BeApproximately(seeded.CompletionPercentage, 0.001);
        abandoned.DurationInSeconds.Should().BeApproximately((seeded.EndedAt!.Value - seeded.StartedAt).TotalSeconds, 0.001);
    }

    [Fact]
    public async Task Only_an_abandoned_session_that_is_the_latest_of_its_tour_is_marked_as_one_that_can_be_resumed()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.TenthExplorer, "explorer");

        var executions = await client.GetFromJsonAsync<PageResult<TourExecutionSummaryDto>>("/api/exploration/tour-executions", JsonOptions);

        executions!.Items.Select(execution => execution.Id).Should().Contain(
            [TourExecutionSeed.TenthExplorersEarlierAbandonedExecutionOfTheVineyards.Id, TourExecutionSeed.TenthExplorersCompletedExecutionOfTheFreeOldTownWalk.Id]);
        executions.Items.Where(execution => execution.CanBeResumed).Should().ContainSingle()
            .Which.Id.Should().Be(TourExecutionSeed.TenthExplorersLatestAbandonedExecutionOfTheVineyards.Id);
    }

    [Fact]
    public async Task Details_of_an_abandoned_session_show_the_walked_and_planned_path_the_arrival_times_and_the_missed_key_points_but_only_count_the_hidden_ones()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.NinthExplorer, "explorer");
        var seeded = TourExecutionSeed.NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk;

        var body = await client.GetStringAsync(ExecutionAddress(seeded));

        var details = JsonSerializer.Deserialize<TourExecutionDetailsDto>(body, JsonOptions);
        var tour = TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint;
        var reached = tour.KeyPoints[0];
        var missed = tour.KeyPoints[1];
        var missedHidden = tour.KeyPoints[2];
        details!.TourName.Should().Be(tour.Name);
        details.IsTourPublished.Should().BeFalse();
        details.WalkedPeriods.Should().ContainSingle()
            .Which.Path.Should().Equal(seeded.Periods[0].Path.Select(point => ToDto(point.Location)));
        details.KeyPoints.Should().BeEquivalentTo(
            [
                new ExecutionKeyPointDto(reached.Id, reached.Name, ToDto(reached.Location), seeded.KeyPointCompletions[0].CompletedAt, false),
                new ExecutionKeyPointDto(missed.Id, missed.Name, ToDto(missed.Location), null, true)
            ],
            options => options
                .WithStrictOrdering()
                .Using<DateTime>(context => context.Subject.Should().BeCloseTo(context.Expectation, StoredTimePrecision))
                .WhenTypeIs<DateTime>());
        details.MissedHiddenKeyPointCount.Should().Be(1);
        body.Should().NotContain(missedHidden.Name).And.NotContain(missedHidden.Id.ToString());
    }

    [Fact]
    public async Task Another_tourists_session_is_reported_as_one_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.NinthExplorer, "explorer");

        var response = await client.GetAsync(ExecutionAddress(TourExecutionSeed.FifthExplorersCompletedExecution));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_list_of_sessions()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/exploration/tour-executions");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_list_of_sessions()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/exploration/tour-executions");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_details_of_a_session()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(ExecutionAddress(TourExecutionSeed.FifthExplorersCompletedExecution));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_details_of_a_session()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(ExecutionAddress(TourExecutionSeed.FifthExplorersCompletedExecution));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static string ExecutionAddress(TourExecution execution) => $"/api/exploration/tour-executions/{execution.Id}";

    private static LocationDto ToDto(Location location) => new(location.Latitude, location.Longitude);
}
