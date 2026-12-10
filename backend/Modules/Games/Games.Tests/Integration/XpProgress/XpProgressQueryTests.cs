using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.XpProgress;
using Games.Domain.Xp;
using Games.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.XpProgress;

public class XpProgressQueryTests : BaseIntegrationTest
{
    private const string Route = "/api/games/xp";

    public XpProgressQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Overview_shows_the_total_xp_and_the_title_of_the_explorer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var account = XpAccountSeed.SecondExplorerWithPathfinderTitle;

        var overview = await client.GetFromJsonAsync<XpOverviewDto>(Route, JsonOptions);

        overview!.TotalXp.Should().Be(account.TotalXp);
        overview.CurrentTitle.Should().Be(XpTitle.Pathfinder);
        overview.XpToNextTitle.Should().Be(account.XpToNextTitle);
        overview.FirstGainAt.Should().Be(account.FirstGainAt);
        overview.EarnedTitles.Should().ContainSingle(earned =>
            earned.Title == XpTitle.Pathfinder && earned.EarnedAt == account.EarnedTitles[0].EarnedAt);
    }

    [Fact]
    public async Task Overview_of_an_explorer_without_an_account_is_empty()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var overview = await client.GetFromJsonAsync<XpOverviewDto>(Route, JsonOptions);

        overview!.TotalXp.Should().Be(0);
        overview.CurrentTitle.Should().BeNull();
        overview.XpToNextTitle.Should().Be(100);
        overview.FirstGainAt.Should().BeNull();
        overview.EarnedTitles.Should().BeEmpty();
    }

    [Fact]
    public async Task History_shows_the_newest_gain_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var expected = XpAccountSeed.SecondExplorerWithPathfinderTitle.Gains
            .OrderByDescending(gain => gain.GainedAt)
            .Select(gain => new XpGainDto(gain.Source, gain.Amount, gain.GainedAt));

        var history = await client.GetFromJsonAsync<PageResult<XpGainDto>>($"{Route}/history", JsonOptions);

        history!.Items.Should().Equal(expected);
        history.TotalCount.Should().Be(XpAccountSeed.SecondExplorerWithPathfinderTitle.Gains.Count);
    }

    [Fact]
    public async Task History_of_an_explorer_does_not_show_the_gains_of_another_explorer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<XpGainDto>>($"{Route}/history", JsonOptions);

        history!.Items.Should().BeEmpty();
        history.TotalCount.Should().Be(0);
    }
}
