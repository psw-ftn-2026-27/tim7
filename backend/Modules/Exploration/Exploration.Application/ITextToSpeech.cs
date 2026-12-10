using Exploration.Domain.Narrations;

namespace Exploration.Application;

// Implemented in Infrastructure by the client of the speech service, or by a fake in development without a key.
// Returns the MP3 audio of the text. A call the service refuses (quota, too many calls, service unavailable)
// throws HttpRequestException; a missing key throws InvalidOperationException before anything is sent.
public interface ITextToSpeech
{
    Task<byte[]> SpeakAsync(string text, VoiceSettings voiceSettings);
}
