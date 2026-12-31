using Exploration.Domain.Postcards;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Postcards;

// Postcards and sessions get the current time when they are made, so the periods are chosen around the day they were made on.
public class PostcardStatisticsCalculatorTests
{
    private readonly PostcardStatisticsCalculator _calculator = new();
    private readonly Guid _tourId = Guid.NewGuid();

    private Postcard CreatePostcard(Guid keyPointId, string keyPointName)
    {
        return new Postcard(WellKnownUsers.Explorer, _tourId, keyPointId, keyPointName, new Location(45.25, 19.86), "/images/exploration/tacka.jpg", Excerpt.BeginningOf("Priča o tački."), null);
    }

    private Postcard CreatePostcard()
    {
        return CreatePostcard(Guid.NewGuid(), "Sahat kula");
    }

    private TourExecution CreateExecutionFromAPostcard()
    {
        return new TourExecution(WellKnownUsers.SecondExplorer, _tourId, new Location(45.25, 19.85), Guid.NewGuid());
    }

    private static DateOnly DayOf(DateTime moment)
    {
        return DateOnly.FromDateTime(moment);
    }

    [Fact]
    public void Postcards_and_sessions_from_the_last_day_of_the_period_count()
    {
        var postcard = CreatePostcard();
        var execution = CreateExecutionFromAPostcard();
        var period = new StatisticsPeriod(DayOf(postcard.CreatedAt).AddDays(-7), DayOf(execution.StartedAt));

        var statistics = _calculator.Calculate(period, [postcard], [execution]);

        statistics.PostcardCount.Should().Be(1);
        statistics.StartedExecutionCount.Should().Be(1);
    }

    [Fact]
    public void Postcards_and_sessions_from_the_day_after_the_period_do_not_count()
    {
        var postcard = CreatePostcard();
        var execution = CreateExecutionFromAPostcard();
        var dayBefore = DayOf(postcard.CreatedAt).AddDays(-1);
        var period = new StatisticsPeriod(dayBefore.AddDays(-7), dayBefore);

        var statistics = _calculator.Calculate(period, [postcard], [execution]);

        statistics.PostcardCount.Should().Be(0);
        statistics.StartedExecutionCount.Should().Be(0);
    }

    [Fact]
    public void Opened_share_covers_all_postcards_and_the_average_time_only_the_opened_ones()
    {
        var openedAfterOneHour = CreatePostcard();
        openedAfterOneHour.Open(null, openedAfterOneHour.CreatedAt.AddHours(1));
        var openedAfterThreeHours = CreatePostcard();
        openedAfterThreeHours.Open(null, openedAfterThreeHours.CreatedAt.AddHours(3));
        List<Postcard> postcards = [openedAfterOneHour, openedAfterThreeHours, CreatePostcard(), CreatePostcard()];
        var period = new StatisticsPeriod(DayOf(postcards[0].CreatedAt), DayOf(postcards[^1].CreatedAt));

        var statistics = _calculator.Calculate(period, postcards, []);

        statistics.OpenedShare.Should().Be(50);
        statistics.AverageTimeToOpening.Should().Be(TimeSpan.FromHours(2));
    }

    [Fact]
    public void Period_without_postcards_has_neither_an_opened_share_nor_an_average_time_but_still_counts_sessions()
    {
        var execution = CreateExecutionFromAPostcard();
        var period = new StatisticsPeriod(DayOf(execution.StartedAt), DayOf(execution.StartedAt));

        var statistics = _calculator.Calculate(period, [], [execution]);

        statistics.PostcardCount.Should().Be(0);
        statistics.OpenedShare.Should().BeNull();
        statistics.AverageTimeToOpening.Should().BeNull();
        statistics.StartedExecutionCount.Should().Be(1);
    }

    [Fact]
    public void Three_key_points_with_the_most_postcards_are_singled_out_by_descending_count()
    {
        var (gateId, towerId, wellId, bridgeId) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        List<Postcard> postcards =
        [
            CreatePostcard(wellId, "Bunar"),
            CreatePostcard(gateId, "Kapija"), CreatePostcard(gateId, "Kapija"),
            CreatePostcard(towerId, "Toranj"), CreatePostcard(towerId, "Toranj"), CreatePostcard(towerId, "Toranj"), CreatePostcard(towerId, "Toranj"),
            CreatePostcard(bridgeId, "Most"), CreatePostcard(bridgeId, "Most"), CreatePostcard(bridgeId, "Most")
        ];
        var period = new StatisticsPeriod(DayOf(postcards[0].CreatedAt), DayOf(postcards[^1].CreatedAt));

        var statistics = _calculator.Calculate(period, postcards, []);

        statistics.TopKeyPoints.Should().Equal(
            new KeyPointPostcards("Toranj", 4),
            new KeyPointPostcards("Most", 3),
            new KeyPointPostcards("Kapija", 2));
    }

    // Seven days back always reaches exactly one week further, so the period has two weeks whatever day the test runs on.
    [Fact]
    public void Week_without_postcards_has_zero()
    {
        var postcard = CreatePostcard();
        var today = DayOf(postcard.CreatedAt);
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var period = new StatisticsPeriod(today.AddDays(-7), today);

        var statistics = _calculator.Calculate(period, [postcard], []);

        statistics.WeeklyPostcards.Should().Equal(
            new WeeklyPostcards(new StatisticsPeriod(today.AddDays(-7), monday.AddDays(-1)), 0),
            new WeeklyPostcards(new StatisticsPeriod(monday, today), 1));
    }
}
