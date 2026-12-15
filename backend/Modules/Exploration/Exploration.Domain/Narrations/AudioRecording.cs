using Shared.Domain;

namespace Exploration.Domain.Narrations;

// An inner entity of the TourNarration aggregate: the audio of one key point and what it was made from (P3).
// It refers to the tour's key point by ID only.
public sealed class AudioRecording : Entity
{
    public Guid KeyPointId { get; private set; }
    public string Text { get; private set; }
    public VoiceSettings VoiceSettings { get; private set; }
    public DateTime GeneratedAt { get; private set; }
    public string File { get; private set; }

    private AudioRecording()
    {
        Text = null!;
        VoiceSettings = null!;
        File = null!;
    }

    internal AudioRecording(Guid keyPointId, string text, VoiceSettings voiceSettings, string file, DateTime generatedAt)
        : base(Guid.NewGuid())
    {
        KeyPointId = keyPointId;
        Text = text;
        // A copy, not the same instance: EF stores each owned VoiceSettings as its own value and rejects one instance in two places.
        VoiceSettings = new VoiceSettings(voiceSettings.Voice, voiceSettings.Speed);
        File = file;
        GeneratedAt = generatedAt;
    }

    internal bool IsCurrentFor(string currentDescription, VoiceSettings currentVoiceSettings)
    {
        return Text == currentDescription && VoiceSettings == currentVoiceSettings;
    }
}
