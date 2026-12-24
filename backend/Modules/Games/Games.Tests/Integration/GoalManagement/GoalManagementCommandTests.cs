using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.GoalManagement;
using Games.Domain.Goals;
using Games.Infrastructure.Jobs;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.Jobs;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GoalManagement;

public class GoalManagementCommandTests : BaseIntegrationTest
{
    private const string BaseUrl = "/api/games/goals";

    private static readonly DateTime NewDeadline = new(2099, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    public GoalManagementCommandTests(GamesApiFactory factory) : base(factory) { }

    public static IEnumerable<object[]> Commands()
    {
        var goalUrl = $"{BaseUrl}/{GoalSeed.ExplorerXpGoal.Id}";

        yield return [HttpMethod.Post.Method, BaseUrl];
        yield return [HttpMethod.Put.Method, goalUrl];
        yield return [HttpMethod.Delete.Method, goalUrl];
    }

    private static CreateGoalDto NewXpGoal(DateTime deadline) => new(GoalKind.Xp, null, 300, deadline);

    [Fact]
    public async Task Explorer_creates_an_active_goal_and_its_expiry_is_scheduled()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var goalCountBefore = arrangeContext.Goals.Count(goal => goal.UserId == WellKnownUsers.Explorer);

        var response = await client.PostAsJsonAsync(BaseUrl, NewXpGoal(NewDeadline), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var id = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Goals.Count(goal => goal.UserId == WellKnownUsers.Explorer).Should().Be(goalCountBefore + 1);
        var stored = assertContext.Goals.Single(goal => goal.Id == id);
        stored.UserId.Should().Be(WellKnownUsers.Explorer);
        stored.Status.Should().Be(GoalStatus.Active);
        stored.TargetValue.Should().Be(300);
        WaitingExpiries(id).Should().Equal(NewDeadline);
    }

    [Fact]
    public async Task Explorer_changes_the_deadline_and_target_of_a_goal_and_its_expiry_moves()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var goal = GoalSeed.ExplorerXpGoal;
        await ScheduleExpiryAsync(goal.Id, goal.Deadline);

        var response = await client.PutAsJsonAsync($"{BaseUrl}/{goal.Id}", new UpdateGoalDto(800, NewDeadline), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.Goals.Single(stored => stored.Id == goal.Id);
        stored.TargetValue.Should().Be(800);
        stored.Deadline.Should().Be(NewDeadline);
        WaitingExpiries(goal.Id).Should().Equal(NewDeadline);
    }

    [Fact]
    public async Task Explorer_deletes_a_goal_and_its_expiry_is_cancelled()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var goal = GoalSeed.ExplorerXpGoal;
        await ScheduleExpiryAsync(goal.Id, goal.Deadline);

        var response = await client.DeleteAsync($"{BaseUrl}/{goal.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Goals.Should().NotContain(stored => stored.Id == goal.Id);
        WaitingExpiries(goal.Id).Should().BeEmpty();
    }

    [Fact]
    public async Task Expiry_job_turns_the_goal_into_an_expired_one()
    {
        var goal = GoalSeed.ExplorerXpGoal;
        using var scope = Factory.Services.CreateScope();
        var handler = scope.ServiceProvider.GetServices<IJobHandler>().Single(handler => handler.Kind == GoalExpiryScheduler.Kind);

        await handler.HandleAsync(goal.Id.ToString());

        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Goals.Single(stored => stored.Id == goal.Id).Status.Should().Be(GoalStatus.Expired);
    }

    [Fact]
    public async Task Explorer_cannot_make_a_sixth_active_goal()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var goalCountBefore = arrangeContext.Goals.Count();

        var response = await client.PostAsJsonAsync(BaseUrl, NewXpGoal(NewDeadline), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Goals.Count().Should().Be(goalCountBefore);
    }

    [Fact]
    public async Task Explorer_cannot_make_a_goal_with_a_deadline_in_the_past()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var goalCountBefore = arrangeContext.Goals.Count();

        var response = await client.PostAsJsonAsync(BaseUrl, NewXpGoal(new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc)), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Goals.Count().Should().Be(goalCountBefore);
    }

    [Fact]
    public async Task Explorer_cannot_change_the_goal_of_another_explorer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var goal = GoalSeed.SecondExplorerFirstOfFiveGoals;

        var response = await client.PutAsJsonAsync($"{BaseUrl}/{goal.Id}", new UpdateGoalDto(800, NewDeadline), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Goals.Single(stored => stored.Id == goal.Id).TargetValue.Should().Be(goal.TargetValue);
    }

    [Fact]
    public async Task Explorer_cannot_delete_an_expired_goal()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var goal = GoalSeed.ExplorerExpiredGoal;

        var response = await client.DeleteAsync($"{BaseUrl}/{goal.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Goals.Should().Contain(stored => stored.Id == goal.Id);
    }

    [Fact]
    public async Task Explorer_cannot_change_a_goal_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"{BaseUrl}/{Guid.NewGuid()}", new UpdateGoalDto(800, NewDeadline), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Explorer_cannot_delete_a_goal_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var goalCountBefore = arrangeContext.Goals.Count();

        var response = await client.DeleteAsync($"{BaseUrl}/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Goals.Count().Should().Be(goalCountBefore);
    }

    [Theory]
    [MemberData(nameof(Commands))]
    public async Task Anonymous_user_cannot_manage_goals(string method, string url)
    {
        var client = Factory.CreateClient();

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [MemberData(nameof(Commands))]
    public async Task Administrator_cannot_manage_goals(string method, string url)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Explorer_sets_the_target_equal_to_the_progress_and_the_goal_is_fulfilled_and_its_expiry_cancelled()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var goal = GoalSeed.ExplorerXpGoalWithProgress;
        await ScheduleExpiryAsync(goal.Id, goal.Deadline);

        var response = await client.PutAsJsonAsync($"{BaseUrl}/{goal.Id}", new UpdateGoalDto(goal.Progress, NewDeadline), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.Goals.Single(item => item.Id == goal.Id);
        stored.Status.Should().Be(GoalStatus.Fulfilled);
        stored.FulfilledAt.Should().NotBeNull();
        WaitingExpiries(goal.Id).Should().BeEmpty();
    }

    [Fact]
    public async Task Explorer_cannot_set_the_target_below_the_progress_and_the_goal_stays_as_it_was()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var goal = GoalSeed.ExplorerXpGoalWithProgress;

        var response = await client.PutAsJsonAsync($"{BaseUrl}/{goal.Id}", new UpdateGoalDto(goal.Progress - 1, NewDeadline), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.Goals.Single(item => item.Id == goal.Id);
        stored.TargetValue.Should().Be(goal.TargetValue);
        stored.Deadline.Should().Be(goal.Deadline);
        stored.Status.Should().Be(GoalStatus.Active);
    }
}
