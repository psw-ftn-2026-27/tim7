using FluentAssertions;
using Identity.Contracts;
using Identity.Core;
using Identity.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Xunit;

namespace Identity.Tests.Integration.Contracts;

public class IdentityApiTests : BaseIntegrationTest
{
    public IdentityApiTests(IdentityApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Users_are_found_by_their_ids_and_unknown_ids_are_left_out()
    {
        using var scope = Factory.Services.CreateScope();
        var identityApi = scope.ServiceProvider.GetRequiredService<IIdentityApi>();
        var unknownId = Guid.Parse("00000000-0000-0000-0009-000000000001");

        var users = await identityApi.GetUsersByIdsAsync(
            [WellKnownUsers.Explorer, UserSeed.ProfiledExplorer.Id, UserSeed.Administrator.Id, unknownId]);

        users.Should().BeEquivalentTo([
            SummaryOf(UserSeed.Explorer),
            SummaryOf(UserSeed.ProfiledExplorer),
            SummaryOf(UserSeed.Administrator)
        ]);
    }

    [Fact]
    public async Task Search_finds_explorers_by_part_of_their_username_regardless_of_case()
    {
        using var scope = Factory.Services.CreateScope();
        var identityApi = scope.ServiceProvider.GetRequiredService<IIdentityApi>();

        var found = await identityApi.SearchExplorersAsync("Explorer");

        found.Should().Contain(SummaryOf(UserSeed.LoneExplorer));
        found.Should().Contain(SummaryOf(UserSeed.SecondExplorer));
        found.Should().Contain(SummaryOf(UserSeed.ProfiledExplorer));
    }

    [Fact]
    public async Task Search_leaves_out_administrators_even_when_their_username_matches()
    {
        using var scope = Factory.Services.CreateScope();
        var identityApi = scope.ServiceProvider.GetRequiredService<IIdentityApi>();

        var found = await identityApi.SearchExplorersAsync("admin");

        found.Should().NotContain(user => user.Id == UserSeed.Administrator.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Search_with_a_blank_username_finds_nobody(string username)
    {
        using var scope = Factory.Services.CreateScope();
        var identityApi = scope.ServiceProvider.GetRequiredService<IIdentityApi>();

        var found = await identityApi.SearchExplorersAsync(username);

        found.Should().BeEmpty();
    }

    [Fact]
    public async Task Followed_users_are_those_whose_follow_request_the_user_sent_and_they_accepted()
    {
        using var scope = Factory.Services.CreateScope();
        var identityApi = scope.ServiceProvider.GetRequiredService<IIdentityApi>();

        var followed = await identityApi.GetFollowedUsersAsync(UserSeed.Explorer.Id);

        followed.Should().Contain(SummaryOf(UserSeed.FollowedExplorer));
        followed.Should().NotContain(user => user.Id == UserSeed.SecondExplorer.Id);
    }

    [Fact]
    public async Task Followers_are_those_who_sent_the_user_a_follow_request_the_user_accepted()
    {
        using var scope = Factory.Services.CreateScope();
        var identityApi = scope.ServiceProvider.GetRequiredService<IIdentityApi>();

        var followers = await identityApi.GetFollowersAsync(UserSeed.Explorer.Id);

        followers.Should().Contain(SummaryOf(UserSeed.SecondExplorer));
        followers.Should().Contain(SummaryOf(UserSeed.ProfiledExplorer));
        followers.Should().NotContain(user => user.Id == UserSeed.FollowedExplorer.Id);
        followers.Should().NotContain(user => user.Id == UserSeed.RequestingExplorer.Id);
    }

    [Fact]
    public async Task Mutual_follows_are_the_followed_users_who_follow_the_user_back()
    {
        using var scope = Factory.Services.CreateScope();
        var identityApi = scope.ServiceProvider.GetRequiredService<IIdentityApi>();

        var mutual = await identityApi.GetMutualFollowsAsync(UserSeed.Explorer.Id);

        mutual.Should().Contain(SummaryOf(UserSeed.MutualExplorer));
        mutual.Should().NotContain(user => user.Id == UserSeed.FollowedExplorer.Id);
        mutual.Should().NotContain(user => user.Id == UserSeed.SecondExplorer.Id);
    }

    [Fact]
    public async Task Suggestions_for_the_user_are_the_people_followed_by_those_the_user_follows_with_the_most_mutual_connections_first()
    {
        using var scope = Factory.Services.CreateScope();
        var identityApi = scope.ServiceProvider.GetRequiredService<IIdentityApi>();

        var suggestions = await identityApi.GetSuggestionsAsync(UserSeed.Explorer.Id);

        suggestions.Should().Contain(SuggestionOf(UserSeed.PopularExplorer, UserSeed.Explorer.Id));
        suggestions.Should().Contain(SuggestionOf(UserSeed.ProfiledExplorer, UserSeed.Explorer.Id));
        suggestions.Should().NotContain(user => user.Id == UserSeed.FollowedExplorer.Id);
        suggestions.Should().BeInDescendingOrder(user => user.MutualConnections);
    }

    private static UserSummary SummaryOf(ApplicationUser user)
    {
        return new UserSummary(user.Id, user.Email!, user.FirstName, user.LastName, user.BirthDate?.Value, user.City?.Name);
    }

    // The suggestion of the user to the given person, with how many of the people the person follows in the seed follow the user.
    private static FollowSuggestion SuggestionOf(ApplicationUser user, Guid suggestedToId)
    {
        var followedIds = IdentitySeed.AcceptedRequests
            .Where(request => request.SenderId == suggestedToId)
            .Select(request => request.RecipientId)
            .ToList();
        var mutualConnections = IdentitySeed.AcceptedRequests.Count(request =>
            request.RecipientId == user.Id && followedIds.Contains(request.SenderId));

        return new FollowSuggestion(user.Id, user.Email!, user.FirstName, user.LastName, mutualConnections);
    }
}
