using System.Net;
using Exploration.Application;
using Exploration.Domain.Narrations;

namespace Exploration.Infrastructure.Speech;

// Stands in for AzureTextToSpeech in the Development environment without a key, so development, the integration tests
// and CI never call the service. It returns a fixed short silent MP3 and calls nothing.
//
// A text that contains RefusedMarker is refused the same way the real client refuses a call the service rejects
// (HttpRequestException with 429 Too Many Requests). The integration tests seed a key point whose description carries
// the marker to check P6, and a developer can type it into a description to try a generation that stops midway.
internal sealed class FakeTextToSpeech : ITextToSpeech
{
    public const string RefusedMarker = "[fake-tts-refuses]";

    // One MPEG-1 Layer III frame at 128 kbps, 44.1 kHz, mono: a 4-byte header and 413 zero bytes, which decode to silence.
    private const int FrameLength = 417;
    private const int FrameCount = 40;

    public Task<byte[]> SpeakAsync(string text, VoiceSettings voiceSettings)
    {
        if (text.Contains(RefusedMarker))
        {
            throw new HttpRequestException("The fake speech service refuses this text.", null, HttpStatusCode.TooManyRequests);
        }

        return Task.FromResult(CreateSilentMp3());
    }

    private static byte[] CreateSilentMp3()
    {
        var audio = new byte[FrameLength * FrameCount];
        for (var frame = 0; frame < FrameCount; frame++)
        {
            var start = frame * FrameLength;
            audio[start] = 0xFF;
            audio[start + 1] = 0xFB;
            audio[start + 2] = 0x90;
            audio[start + 3] = 0xC4;
        }
        return audio;
    }
}
