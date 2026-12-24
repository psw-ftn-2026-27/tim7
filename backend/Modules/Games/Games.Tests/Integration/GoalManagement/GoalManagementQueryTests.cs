using Shared.Domain;
using Games.Domain.Goals;
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Goals;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GoalManagement;

public class GoalManagementQueryTests : BaseIntegrationTest
{
    private const string BaseUrl = "/api/games/goals";

    public GoalManagementQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Active_goals_hold_only_the_active_goals_of_the_explorer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expected = GoalSeed.All
            .Where(goal => goal.UserId == WellKnownUsers.Explorer && goal.Status == Games.Domain.Goals.GoalStatus.Active)
            .Select(goal => goal.Id);

        var goals = await client.GetFromJsonAsync<List<GoalDto>>(BaseUrl, JsonOptions);

        goals!.Select(goal => goal.Id).Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Goal_shows_what_the_edit_form_needs()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var goal = GoalSeed.ExplorerQuizGoal;

        var shown = await client.GetFromJsonAsync<GoalDto>($"{BaseUrl}/{goal.Id}", JsonOptions);

        shown!.Kind.Should().Be(goal.Type.Kind);
        shown.ChallengeKind.Should().Be(goal.Type.ChallengeKind);
        shown.TargetValue.Should().Be(goal.TargetValue);
        shown.Deadline.Should().Be(goal.Deadline);
    }

    [Fact]
    public async Task Goal_of_another_explorer_is_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"{BaseUrl}/{GoalSeed.SecondExplorerFirstOfFiveGoals.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_goals()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(BaseUrl);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_goals()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(BaseUrl);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Active_goal_shows_its_progress()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var goal = GoalSeed.ExplorerXpGoalWithProgress;

        var goals = await client.GetFromJsonAsync<List<GoalDto>>(BaseUrl, JsonOptions);

        goals!.Single(shown => shown.Id == goal.Id).Progress.Should().Be(goal.Progress);
    }

    [Fact]
    public async Task History_holds_only_the_fulfilled_and_expired_goals_of_the_explorer_most_recent_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expected = GoalSeed.All
            .Where(goal => goal.UserId == WellKnownUsers.Explorer && goal.Status != GoalStatus.Active)
            .OrderByDescending(goal => goal.FulfilledAt ?? goal.Deadline)
            .Select(goal => goal.Id);

        var history = await client.GetFromJsonAsync<PageResult<GoalHistoryItemDto>>($"{BaseUrl}/history?page=1&pageSize=50", JsonOptions);

        history!.Items.Select(item => item.Id).Should().Equal(expected);
        history.Items.Single(item => item.Id == GoalSeed.ExplorerFulfilledXpGoal.Id).FulfilledAt
            .Should().Be(GoalSeed.ExplorerFulfilledXpGoal.FulfilledAt);
        history.Items.Single(item => item.Id == GoalSeed.ExplorerExpiredXpGoal.Id).FulfilledAt.Should().BeNull();
    }

    [Fact]
    public async Task History_is_returned_page_by_page()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<GoalHistoryItemDto>>($"{BaseUrl}/history?page=1&pageSize=1", JsonOptions);

        history!.Items.Should().HaveCount(1);
        history.TotalCount.Should().BeGreaterThan(1);
    }

    [Fact]
    public async Task Statistics_hold_the_fulfilled_percent_per_kind_and_the_average_time_to_fulfil()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var fulfilled = new[] { GoalSeed.ExplorerFulfilledXpGoal, GoalSeed.ExplorerFulfilledQuizGoal };
        var expectedAverage = fulfilled.Average(goal => (goal.FulfilledAt!.Value - goal.CreatedAt).TotalHours);

        var statistics = await client.GetFromJsonAsync<GoalStatisticsDto>($"{BaseUrl}/statistics", JsonOptions);

        statistics!.ByKind.Single(item => item.Kind == GoalKind.Xp).FulfilledPercent.Should().Be(50);
        statistics.ByKind.Single(item => item.Kind == GoalKind.Challenges).FulfilledPercent.Should().Be(100);
        statistics.ByKind.Single(item => item.Kind == GoalKind.TreasureHunts).FulfilledPercent.Should().Be(0);
        statistics.AverageFulfillmentHours.Should().BeApproximately(expectedAverage, 0.001);
    }

    [Fact]
    public async Task Statistics_of_an_explorer_without_ended_goals_have_no_data()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var statistics = await client.GetFromJsonAsync<GoalStatisticsDto>($"{BaseUrl}/statistics", JsonOptions);

        statistics!.ByKind.Should().OnlyContain(item => item.FulfilledPercent == null);
        statistics.AverageFulfillmentHours.Should().BeNull();
    }

    [Theory]
    [InlineData("history")]
    [InlineData("statistics")]
    public async Task Anonymous_user_cannot_see_the_history_or_statistics(string path)
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"{BaseUrl}/{path}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("history")]
    [InlineData("statistics")]
    public async Task Administrator_cannot_see_the_history_or_statistics(string path)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"{BaseUrl}/{path}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
