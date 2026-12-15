using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Identity.Core.Connections;
using Identity.Core.Following;
using Identity.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Identity.Tests.Integration.Following;

public class FollowingQueryTests : BaseIntegrationTest
{
    public FollowingQueryTests(IdentityApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Followers_list_shows_the_seeded_followers()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var followers = await client.GetFromJsonAsync<PageResult<UserDto>>("/api/identity/followers", JsonOptions);

        followers!.Items.Should().ContainSingle(user =>
            user.Id == UserSeed.SecondExplorer.Id && user.Email == UserSeed.SecondExplorer.Email);
        followers.Items.Should().ContainSingle(user =>
            user.Id == UserSeed.ProfiledExplorer.Id
            && user.FirstName == UserSeed.ProfiledExplorer.FirstName
            && user.LastName == UserSeed.ProfiledExplorer.LastName);
        followers.Items.Should().NotContain(user => user.Id == UserSeed.FollowedExplorer.Id);
        followers.Items.Should().NotContain(user => user.Id == UserSeed.RequestingExplorer.Id);
    }

    [Fact]
    public async Task Followers_list_marks_as_mutual_exactly_the_followers_the_user_follows_back()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var followers = await client.GetFromJsonAsync<PageResult<UserDto>>("/api/identity/followers", JsonOptions);

        followers!.Items.Should().ContainSingle(user => user.Id == UserSeed.MutualExplorer.Id && user.IsMutual);
        followers.Items.Where(user => user.Id != UserSeed.MutualExplorer.Id).Should().NotBeEmpty()
            .And.OnlyContain(user => !user.IsMutual);
    }

    [Fact]
    public async Task Following_list_marks_as_mutual_exactly_the_followed_users_who_follow_back()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var following = await client.GetFromJsonAsync<PageResult<UserDto>>("/api/identity/following", JsonOptions);

        following!.Items.Should().ContainSingle(user => user.Id == UserSeed.MutualExplorer.Id && user.IsMutual);
        following.Items.Should().ContainSingle(user => user.Id == UserSeed.FollowedExplorer.Id && !user.IsMutual);
        following.Items.Should().NotContain(user => user.Id == UserSeed.AwaitedExplorer.Id);
    }

    [Fact]
    public async Task Follow_counts_include_only_accepted_follows_and_no_pending_requests()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var counts = await client.GetFromJsonAsync<FollowCountsDto>("/api/identity/follow-counts", JsonOptions);

        counts!.Followers.Should().Be(IdentitySeed.AcceptedRequests.Count(request => request.RecipientId == WellKnownUsers.Explorer));
        counts.Following.Should().Be(IdentitySeed.AcceptedRequests.Count(request => request.SenderId == WellKnownUsers.Explorer));
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_follow_counts()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/identity/follow-counts");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Received_requests_show_the_seeded_pending_requests()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var requests = await client.GetFromJsonAsync<FollowRequestsDto>("/api/identity/requests", JsonOptions);

        requests!.Received.Should().ContainSingle(request =>
            request.UserId == UserSeed.RequestingExplorer.Id
            && request.Email == UserSeed.RequestingExplorer.Email
            && request.FirstName == UserSeed.RequestingExplorer.FirstName
            && request.LastName == UserSeed.RequestingExplorer.LastName
            && request.Status == FollowRequestStatus.Pending);
        requests.Received.Should().NotContain(request => request.UserId == UserSeed.SecondExplorer.Id);
    }

    [Fact]
    public async Task Search_finds_users_by_part_of_their_email_with_their_relationship_to_the_caller()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var found = await client.GetFromJsonAsync<PageResult<FoundUserDto>>(
            "/api/identity/users?email=EXPLORER", JsonOptions);

        found!.TotalCount.Should().Be(UserSeed.Users.Count(user =>
            user.Id != WellKnownUsers.Explorer && user.Email!.Contains("explorer")));
        found.Items.Should().NotContain(user => user.Id == WellKnownUsers.Explorer);
        found.Items.Should().NotContain(user => user.Id == UserSeed.Administrator.Id);
        found.Items.Should().ContainSingle(user =>
            user.Id == UserSeed.FollowedExplorer.Id && user.Status == RelationshipStatus.Following);
        found.Items.Should().ContainSingle(user =>
            user.Id == UserSeed.AwaitedExplorer.Id && user.Status == RelationshipStatus.Pending);
        found.Items.Should().ContainSingle(user =>
            user.Id == UserSeed.SecondExplorer.Id && user.Status == RelationshipStatus.None);
        found.Items.Should().ContainSingle(user =>
            user.Id == UserSeed.ProfiledExplorer.Id
            && user.FirstName == UserSeed.ProfiledExplorer.FirstName
            && user.LastName == UserSeed.ProfiledExplorer.LastName);
    }

    [Fact]
    public async Task Suggestions_offer_the_people_followed_by_those_the_user_follows_with_the_most_mutual_connections_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var suggestions = await client.GetFromJsonAsync<List<SuggestedUserDto>>("/api/identity/suggestions", JsonOptions);

        suggestions.Should().ContainSingle(user =>
            user.Id == UserSeed.PopularExplorer.Id
            && user.Email == UserSeed.PopularExplorer.Email
            && user.MutualConnections == SeededMutualConnections(WellKnownUsers.Explorer, UserSeed.PopularExplorer.Id));
        suggestions.Should().ContainSingle(user =>
            user.Id == UserSeed.ProfiledExplorer.Id
            && user.FirstName == UserSeed.ProfiledExplorer.FirstName
            && user.LastName == UserSeed.ProfiledExplorer.LastName
            && user.MutualConnections == SeededMutualConnections(WellKnownUsers.Explorer, UserSeed.ProfiledExplorer.Id));
        suggestions.Should().BeInDescendingOrder(user => user.MutualConnections);
    }

    [Fact]
    public async Task Suggestions_leave_out_the_user_the_followed_people_and_those_with_a_pending_or_rejected_request()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var suggestions = await client.GetFromJsonAsync<List<SuggestedUserDto>>("/api/identity/suggestions", JsonOptions);

        suggestions.Should().NotContain(user => user.Id == WellKnownUsers.Explorer);
        suggestions.Should().NotContain(user => user.Id == UserSeed.FollowedExplorer.Id);
        suggestions.Should().NotContain(user => user.Id == UserSeed.AwaitedExplorer.Id);
        suggestions.Should().NotContain(user => user.Id == UserSeed.RejectingExplorer.Id);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_suggestions()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/identity/suggestions");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Search_does_not_find_administrators()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var found = await client.GetFromJsonAsync<PageResult<FoundUserDto>>(
            $"/api/identity/users?email={UserSeed.Administrator.Email}", JsonOptions);

        found!.Items.Should().NotContain(user => user.Id == UserSeed.Administrator.Id);
    }

    // How many of the people the user follows in the seed follow the suggested person.
    private static int SeededMutualConnections(Guid userId, Guid suggestedUserId)
    {
        var followedIds = IdentitySeed.AcceptedRequests
            .Where(request => request.SenderId == userId)
            .Select(request => request.RecipientId)
            .ToList();

        return IdentitySeed.AcceptedRequests.Count(request =>
            request.RecipientId == suggestedUserId && followedIds.Contains(request.SenderId));
    }
}
