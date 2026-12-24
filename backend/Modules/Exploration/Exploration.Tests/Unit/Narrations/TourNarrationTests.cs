using Exploration.Domain.Narrations;
using FluentAssertions;
using Xunit;

namespace Exploration.Tests.Unit.Narrations;

public class TourNarrationTests
{
    private static readonly VoiceSettings Jenny = new("en-US-JennyNeural", NarrationSpeed.Normal);

    [Fact]
    public void Recording_of_a_key_point_whose_description_changed_is_outdated()
    {
        var keyPointId = Guid.NewGuid();
        var narration = TourNarration.Enable(Guid.NewGuid(), Jenny);
        narration.Record(keyPointId, "The starting point of the walk.", Jenny, "first.mp3", DateTime.UtcNow);

        var state = narration.StateOf(keyPointId, "The starting point of the walk, by the river.");

        state.Should().Be(RecordingState.Outdated);
    }

    [Fact]
    public void Changing_the_voice_makes_every_recording_of_the_tour_outdated()
    {
        var firstKeyPointId = Guid.NewGuid();
        var secondKeyPointId = Guid.NewGuid();
        var narration = TourNarration.Enable(Guid.NewGuid(), Jenny);
        narration.Record(firstKeyPointId, "The first stop.", Jenny, "first.mp3", DateTime.UtcNow);
        narration.Record(secondKeyPointId, "The second stop.", Jenny, "second.mp3", DateTime.UtcNow);

        narration.ChangeVoice(new VoiceSettings("en-US-JennyNeural", NarrationSpeed.Fast));

        narration.StateOf(firstKeyPointId, "The first stop.").Should().Be(RecordingState.Outdated);
        narration.StateOf(secondKeyPointId, "The second stop.").Should().Be(RecordingState.Outdated);
    }
}
