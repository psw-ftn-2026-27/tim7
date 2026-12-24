namespace Exploration.Domain.Narrations;

// Whether a key point's recording matches its current description and the narration's current voice settings (P4).
public enum RecordingState
{
    Current,
    Outdated,
    Missing
}
