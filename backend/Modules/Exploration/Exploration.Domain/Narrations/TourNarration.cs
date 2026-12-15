using Shared.Domain;

namespace Exploration.Domain.Narrations;

// The audio narration of a tour. It refers to the tour and its key points by ID only.
public sealed class TourNarration : AggregateRoot
{
    private readonly List<AudioRecording> _recordings = [];

    public Guid TourId { get; private set; }
    public VoiceSettings VoiceSettings { get; private set; }
    public IReadOnlyList<AudioRecording> Recordings => _recordings;

    private TourNarration()
    {
        VoiceSettings = null!;
    }

    private TourNarration(Guid tourId, VoiceSettings voiceSettings)
        : base(Guid.NewGuid())
    {
        TourId = tourId;
        VoiceSettings = voiceSettings;
    }

    public static TourNarration Enable(Guid tourId, VoiceSettings voiceSettings)
    {
        return new TourNarration(tourId, voiceSettings);
    }

    // The recordings stay, but none of them matches the new settings any more, so all become outdated (P4).
    public void ChangeVoice(VoiceSettings voiceSettings)
    {
        VoiceSettings = voiceSettings;
    }

    // Replaces the key point's recording and returns the file of the previous one, which the caller deletes (P11).
    public string? Record(Guid keyPointId, string text, VoiceSettings voiceSettings, string file, DateTime now)
    {
        var previous = FindRecording(keyPointId);
        if (previous is not null)
        {
            _recordings.Remove(previous);
        }

        _recordings.Add(new AudioRecording(keyPointId, text, voiceSettings, file, now));
        return previous?.File;
    }

    public RecordingState StateOf(Guid keyPointId, string currentDescription)
    {
        var recording = FindRecording(keyPointId);
        if (recording is null)
        {
            return RecordingState.Missing;
        }

        return recording.IsCurrentFor(currentDescription, VoiceSettings) ? RecordingState.Current : RecordingState.Outdated;
    }

    // Called when the key point is removed from the tour; returns the file of its recording, which the caller deletes.
    public string? RemoveRecording(Guid keyPointId)
    {
        var recording = FindRecording(keyPointId);
        if (recording is null)
        {
            return null;
        }

        _recordings.Remove(recording);
        return recording.File;
    }

    // Returns the files of all recordings, which the caller deletes together with the narration (P8).
    public List<string> Disable()
    {
        return _recordings.Select(recording => recording.File).ToList();
    }

    private AudioRecording? FindRecording(Guid keyPointId)
    {
        return _recordings.FirstOrDefault(recording => recording.KeyPointId == keyPointId);
    }
}
