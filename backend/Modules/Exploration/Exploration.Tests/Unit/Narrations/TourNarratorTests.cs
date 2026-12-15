using Exploration.Domain.Narrations;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Narrations;

public class TourNarratorTests
{
    private static readonly VoiceSettings Jenny = new("en-US-JennyNeural", NarrationSpeed.Normal);

    private readonly TourNarrator _narrator = new();

    private static Tour CreateDraftTour()
    {
        var tour = new Tour(WellKnownUsers.Explorer, "Fortress walk", new string('o', 100), TourDifficulty.Easy, ["history"], new RecommendedGroupSize(2, 6));
        tour.AddTransportTime(TransportMode.Walking, 120);
        tour.AddKeyPoint("Upper plateau", "The starting point of the walk.", "/images/exploration/tacka.jpg", new Location(45.25, 19.86), null, true);
        tour.AddKeyPoint("Clock tower", "A clock with reversed hands.", "/images/exploration/tacka.jpg", new Location(45.26, 19.87), null, false);
        return tour;
    }

    [Fact]
    public void Only_key_points_without_a_current_recording_and_with_a_description_of_at_most_3000_characters_are_chosen_for_generation()
    {
        var tour = CreateDraftTour();
        tour.AddKeyPoint("Gallery", new string('g', 3000), "/images/exploration/tacka.jpg", new Location(45.27, 19.88), null, false);
        tour.AddKeyPoint("Bastion", new string('b', 3001), "/images/exploration/tacka.jpg", new Location(45.28, 19.89), null, false);
        var keyPoints = tour.KeyPoints;
        var narration = TourNarration.Enable(tour.Id, Jenny);
        narration.Record(keyPoints[0].Id, keyPoints[0].Description, Jenny, "first.mp3", DateTime.UtcNow);

        var chosen = _narrator.PointsToGenerate(tour, narration);

        chosen.Select(keyPoint => keyPoint.Id).Should().Equal(keyPoints[1].Id, keyPoints[2].Id);
    }

    [Fact]
    public void Narration_of_a_published_tour_cannot_be_changed()
    {
        var tour = CreateDraftTour();
        tour.Publish(new TourPrice(true, null));

        var change = () => _narrator.EnsureCanChange(tour, WellKnownUsers.Explorer);

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tour_with_an_outdated_recording_is_not_ready_for_publishing()
    {
        var tour = CreateDraftTour();
        var keyPoints = tour.KeyPoints;
        var narration = TourNarration.Enable(tour.Id, Jenny);
        narration.Record(keyPoints[0].Id, keyPoints[0].Description, Jenny, "first.mp3", DateTime.UtcNow);
        narration.Record(keyPoints[1].Id, "An older description of the clock tower.", Jenny, "second.mp3", DateTime.UtcNow);

        var ensure = () => _narrator.EnsureReadyForPublishing(tour, narration);

        ensure.Should().Throw<DomainException>();
    }
}
