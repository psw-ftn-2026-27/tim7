using Exploration.Domain.Postcards;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Postcards;

public class PostcardMakerTests
{
    private readonly PostcardMaker _maker = new();

    private static Tour CreatePublishedTour()
    {
        var tour = new Tour(WellKnownUsers.SecondExplorer, "Šetnja tvrđavom", new string('o', 100), TourDifficulty.Easy, ["istorija"], new RecommendedGroupSize(2, 6));
        tour.AddTransportTime(TransportMode.Walking, 120);
        tour.AddKeyPoint("Prva", "Priča prve tačke.", "/images/exploration/prva.jpg", new Location(45.25, 19.86), null, true);
        tour.AddKeyPoint("Druga", "Priča druge tačke.", "/images/exploration/druga.jpg", new Location(45.26, 19.87), null, false);
        tour.Publish(new TourPrice(true, null));
        return tour;
    }

    private static TourExecution CreateExecutionPastTheFirstKeyPoint(Tour tour)
    {
        var execution = new TourExecution(WellKnownUsers.Explorer, tour.Id, new Location(45.25, 19.85));
        execution.CompleteKeyPoint(tour.KeyPoints[0].Id, tour.KeyPoints.Count);
        return execution;
    }

    [Fact]
    public void Tourist_cannot_make_a_postcard_from_a_key_point_they_have_not_completed()
    {
        var tour = CreatePublishedTour();
        var execution = CreateExecutionPastTheFirstKeyPoint(tour);

        var make = () => _maker.Make(WellKnownUsers.Explorer, tour, [execution], tour.KeyPoints[1], null, null, null);

        make.Should().Throw<DomainException>();
    }

    [Fact]
    public void Key_point_completed_in_a_session_that_was_abandoned_later_is_enough_for_a_postcard()
    {
        var tour = CreatePublishedTour();
        var execution = CreateExecutionPastTheFirstKeyPoint(tour);
        execution.Abandon();

        var make = () => _maker.Make(WellKnownUsers.Explorer, tour, [execution], tour.KeyPoints[0], null, null, null);

        make.Should().NotThrow();
    }

    [Fact]
    public void Postcard_without_the_tourists_photo_carries_the_image_of_the_key_point()
    {
        var tour = CreatePublishedTour();
        var execution = CreateExecutionPastTheFirstKeyPoint(tour);

        var postcard = _maker.Make(WellKnownUsers.Explorer, tour, [execution], tour.KeyPoints[0], null, null, null);

        postcard.Image.Should().Be(tour.KeyPoints[0].Image);
    }
}
