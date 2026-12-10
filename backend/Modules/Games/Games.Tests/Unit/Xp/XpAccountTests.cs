using FluentAssertions;
using Games.Domain.Xp;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.Xp;

public class XpAccountTests
{
    private static readonly DateTime Earlier = new(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Later = new(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc);

    private static XpAccount NewAccount() => new(Guid.NewGuid());

    [Fact]
    public void Gain_that_crosses_a_threshold_brings_the_title_with_the_time_of_that_gain()
    {
        var account = NewAccount();
        account.EarnXp(XpSource.Quiz, 60, Earlier);

        account.EarnXp(XpSource.LocationChallenge, 50, Later);

        account.EarnedTitles.Should().ContainSingle(earned => earned.Title == XpTitle.Pathfinder && earned.EarnedAt == Later);
        account.CurrentTitle.Should().Be(XpTitle.Pathfinder);
        account.TotalXp.Should().Be(110);
    }

    [Fact]
    public void Gain_across_two_thresholds_brings_both_titles_with_the_same_time()
    {
        var account = NewAccount();

        account.EarnXp(XpSource.SocialChallenge, 600, Later);

        account.EarnedTitles.Should().BeEquivalentTo(
        [
            new { Title = XpTitle.Pathfinder, EarnedAt = Later },
            new { Title = XpTitle.Trailblazer, EarnedAt = Later }
        ]);
    }

    [Fact]
    public void Gain_of_zero_is_not_recorded()
    {
        var account = NewAccount();

        account.EarnXp(XpSource.LocationChallenge, 0, Earlier);

        account.Gains.Should().BeEmpty();
    }

    [Fact]
    public void Negative_gain_is_rejected()
    {
        var account = NewAccount();

        var earning = () => account.EarnXp(XpSource.Quiz, -5, Earlier);

        earning.Should().Throw<DomainException>();
    }

    [Fact]
    public void Account_without_xp_needs_100_xp_for_the_first_title()
    {
        var account = NewAccount();

        account.XpToNextTitle.Should().Be(100);
        account.CurrentTitle.Should().BeNull();
    }

    [Fact]
    public void Account_with_the_highest_title_has_no_next_title_and_keeps_adding_xp()
    {
        var account = NewAccount();
        account.EarnXp(XpSource.TreasureHunt, 1500, Earlier);

        account.EarnXp(XpSource.Quiz, 40, Later);

        account.CurrentTitle.Should().Be(XpTitle.CityLegend);
        account.XpToNextTitle.Should().BeNull();
        account.TotalXp.Should().Be(1540);
    }
}
