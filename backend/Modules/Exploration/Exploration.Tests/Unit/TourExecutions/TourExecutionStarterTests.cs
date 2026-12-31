using Exploration.Domain.Postcards;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourExecutionStarterTests
{
    private static readonly Location StartLocation = new(45.25, 19.85);

    private readonly TourExecutionStarter _starter = new();

    private static Tour CreatePublishedTour(TourPrice price)
    {
        var tour = new Tour(WellKnownUsers.SecondExplorer, "Šetnja tvrđavom", new string('o', 100), TourDifficulty.Easy, ["istorija"], new RecommendedGroupSize(2, 6));
        tour.AddTransportTime(TransportMode.Walking, 120);
        tour.AddKeyPoint("Prva", "Opis tačke.", "/images/exploration/tacka.jpg", new Location(45.25, 19.86), null, true);
        tour.AddKeyPoint("Druga", "Opis tačke.", "/images/exploration/tacka.jpg", new Location(45.26, 19.87), null, false);
        tour.Publish(price);
        return tour;
    }

    private static TourExecution CreateAbandonedExecution(Tour tour)
    {
        var execution = new TourExecution(WellKnownUsers.Explorer, tour.Id, StartLocation);
        execution.Abandon();
        return execution;
    }

    private static Postcard CreatePostcard(Guid touristId, Tour tour)
    {
        var keyPoint = tour.KeyPoints[0];
        return new Postcard(touristId, tour.Id, keyPoint.Id, keyPoint.Name, keyPoint.Location, keyPoint.Image, Excerpt.BeginningOf(keyPoint.Description), null);
    }

    [Fact]
    public void A_tour_that_is_neither_free_nor_purchased_cannot_be_started()
    {
        var tour = CreatePublishedTour(new TourPrice(false, 50m));

        var start = () => _starter.Start(WellKnownUsers.Explorer, tour, StartLocation, false, null, null);

        start.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_free_tour_can_be_started_without_a_purchase()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));

        var execution = _starter.Start(WellKnownUsers.Explorer, tour, StartLocation, false, null, null);

        execution.TourId.Should().Be(tour.Id);
        execution.Status.Should().Be(TourExecutionStatus.Active);
    }

    [Fact]
    public void Starting_the_tour_that_is_already_active_returns_the_existing_session_instead_of_a_new_one()
    {
        var tour = CreatePublishedTour(new TourPrice(false, 50m));
        var activeExecution = new TourExecution(WellKnownUsers.Explorer, tour.Id, StartLocation);

        var execution = _starter.Start(WellKnownUsers.Explorer, tour, new Location(45.30, 19.90), true, activeExecution, null);

        execution.Should().BeSameAs(activeExecution);
    }

    [Fact]
    public void Another_tour_cannot_be_started_while_one_is_active()
    {
        var activeTour = CreatePublishedTour(new TourPrice(false, 50m));
        var otherTour = CreatePublishedTour(new TourPrice(false, 50m));
        var activeExecution = new TourExecution(WellKnownUsers.Explorer, activeTour.Id, StartLocation);

        var start = () => _starter.Start(WellKnownUsers.Explorer, otherTour, StartLocation, true, activeExecution, null);

        start.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_tourist_without_an_active_session_gets_a_new_active_session_at_the_start_location()
    {
        var tour = CreatePublishedTour(new TourPrice(false, 50m));

        var execution = _starter.Start(WellKnownUsers.Explorer, tour, StartLocation, true, null, null);

        execution.TouristId.Should().Be(WellKnownUsers.Explorer);
        execution.TourId.Should().Be(tour.Id);
        execution.Status.Should().Be(TourExecutionStatus.Active);
        execution.StartLocation.Should().Be(StartLocation);
    }

    [Fact]
    public void A_new_session_remembers_the_postcard_of_the_tour_that_another_tourist_made()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var postcard = CreatePostcard(WellKnownUsers.SecondExplorer, tour);

        var execution = _starter.Start(WellKnownUsers.Explorer, tour, StartLocation, false, null, postcard);

        execution.PostcardId.Should().Be(postcard.Id);
    }

    [Fact]
    public void A_tour_started_with_a_postcard_of_another_tour_starts_without_it()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var otherTour = CreatePublishedTour(new TourPrice(true, null));
        var postcard = CreatePostcard(WellKnownUsers.SecondExplorer, otherTour);

        var execution = _starter.Start(WellKnownUsers.Explorer, tour, StartLocation, false, null, postcard);

        execution.TourId.Should().Be(tour.Id);
        execution.PostcardId.Should().BeNull();
    }

    [Fact]
    public void The_tourist_who_made_the_postcard_starts_the_tour_without_it()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var postcard = CreatePostcard(WellKnownUsers.Explorer, tour);

        var execution = _starter.Start(WellKnownUsers.Explorer, tour, StartLocation, false, null, postcard);

        execution.TourId.Should().Be(tour.Id);
        execution.PostcardId.Should().BeNull();
    }

    [Fact]
    public void A_session_that_is_not_the_latest_of_its_tour_cannot_be_resumed()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var execution = CreateAbandonedExecution(tour);
        var latestExecution = CreateAbandonedExecution(tour);

        var resume = () => _starter.Resume(execution, tour, false, latestExecution, null, DateTime.UtcNow);

        resume.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_abandoned_session_cannot_be_resumed_while_another_one_is_active()
    {
        var tour = CreatePublishedTour(new TourPrice(true, null));
        var otherTour = CreatePublishedTour(new TourPrice(true, null));
        var execution = CreateAbandonedExecution(tour);
        var activeExecution = new TourExecution(WellKnownUsers.Explorer, otherTour.Id, StartLocation);

        var resume = () => _starter.Resume(execution, tour, false, execution, activeExecution, DateTime.UtcNow);

        resume.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_session_of_a_paid_tour_that_is_not_purchased_cannot_be_resumed()
    {
        var tour = CreatePublishedTour(new TourPrice(false, 50m));
        var execution = CreateAbandonedExecution(tour);

        var resume = () => _starter.Resume(execution, tour, false, execution, null, DateTime.UtcNow);

        resume.Should().Throw<DomainException>();
    }
}
