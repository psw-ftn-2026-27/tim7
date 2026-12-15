using Exploration.Domain.Narrations;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Narrations;

public class NarrationListeningTests
{
    private static readonly Location StartLocation = new(45.25, 19.85);

    private readonly NarrationListening _listening = new();

    private static Tour CreatePublishedTour()
    {
        var tour = new Tour(WellKnownUsers.SecondExplorer, "Fortress walk", new string('o', 100), TourDifficulty.Easy, ["history"], new RecommendedGroupSize(2, 6));
        tour.AddTransportTime(TransportMode.Walking, 120);
        tour.AddKeyPoint("Upper plateau", "The starting point of the walk.", "/images/exploration/tacka.jpg", new Location(45.25, 19.86), null, true);
        tour.AddKeyPoint("Clock tower", "A clock with reversed hands.", "/images/exploration/tacka.jpg", new Location(45.26, 19.87), null, false);
        tour.Publish(new TourPrice(true, null));
        return tour;
    }

    [Fact]
    public void Tourist_whose_session_of_the_tour_was_abandoned_cannot_listen_to_its_recordings()
    {
        var tour = CreatePublishedTour();
        var abandonedExecution = new TourExecution(WellKnownUsers.Explorer, tour.Id, StartLocation);
        abandonedExecution.Abandon();

        var listen = () => _listening.EnsureCanListen(tour, [abandonedExecution], WellKnownUsers.Explorer);

        listen.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tourist_with_an_active_session_of_another_tour_cannot_listen_to_this_tours_recordings()
    {
        var tour = CreatePublishedTour();
        var otherTour = CreatePublishedTour();
        var activeExecution = new TourExecution(WellKnownUsers.Explorer, otherTour.Id, StartLocation);

        var listen = () => _listening.EnsureCanListen(tour, [activeExecution], WellKnownUsers.Explorer);

        listen.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tourist_who_completed_the_tour_can_listen_to_its_recordings()
    {
        var tour = CreatePublishedTour();
        var completedExecution = new TourExecution(WellKnownUsers.Explorer, tour.Id, StartLocation);
        completedExecution.CompleteKeyPoint(tour.KeyPoints[0].Id, tour.KeyPoints.Count);
        completedExecution.CompleteKeyPoint(tour.KeyPoints[1].Id, tour.KeyPoints.Count);

        var listen = () => _listening.EnsureCanListen(tour, [completedExecution], WellKnownUsers.Explorer);

        listen.Should().NotThrow();
    }

    [Fact]
    public void Author_of_the_tour_can_listen_to_its_recordings_without_a_session()
    {
        var tour = CreatePublishedTour();

        var listen = () => _listening.EnsureCanListen(tour, [], WellKnownUsers.SecondExplorer);

        listen.Should().NotThrow();
    }
}
