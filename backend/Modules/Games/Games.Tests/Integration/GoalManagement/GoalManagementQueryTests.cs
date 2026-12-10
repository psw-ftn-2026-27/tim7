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
}
