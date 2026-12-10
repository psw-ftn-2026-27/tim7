namespace Exploration.Application.NarrationAuthoring;

// A tour without narration is a 200 with IsEnabled false and no key points, so that "not enabled yet" is not an error.
public sealed record NarrationDto(bool IsEnabled, VoiceSettingsDto? VoiceSettings, List<KeyPointRecordingDto> KeyPoints);
