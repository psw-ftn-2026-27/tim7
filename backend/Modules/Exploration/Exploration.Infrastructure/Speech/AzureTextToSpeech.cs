using System.Security;
using System.Text;
using Exploration.Application;
using Exploration.Domain.Narrations;
using Microsoft.Extensions.Configuration;

namespace Exploration.Infrastructure.Speech;

// The client of Azure Speech text to speech: one POST per text, the response body is the MP3 file.
// A refused call (429 for the free tier's limits, any other error answer, or no connection) throws HttpRequestException
// and is never retried here.
internal sealed class AzureTextToSpeech : ITextToSpeech
{
    private const string OutputFormat = "audio-24khz-48kbitrate-mono-mp3";

    private readonly HttpClient _httpClient;
    private readonly string? _region;
    private readonly string? _key;

    public AzureTextToSpeech(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _region = configuration["AzureSpeech:Region"];
        _key = configuration["AzureSpeech:Key"];
    }

    public async Task<byte[]> SpeakAsync(string text, VoiceSettings voiceSettings)
    {
        // Not a domain rule: without a key the server is misconfigured, so the middleware answers with a logged 500.
        if (string.IsNullOrWhiteSpace(_key))
        {
            throw new InvalidOperationException("Configuration value 'AzureSpeech:Key' is missing.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, $"https://{_region}.tts.speech.microsoft.com/cognitiveservices/v1");
        request.Headers.Add("Ocp-Apim-Subscription-Key", _key);
        request.Headers.Add("X-Microsoft-OutputFormat", OutputFormat);
        request.Headers.Add("User-Agent", "explorer");
        request.Content = new StringContent(ToSsml(text, voiceSettings), Encoding.UTF8, "application/ssml+xml");

        using var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync();
    }

    // The voice and the text are XML-escaped, so a description cannot break the SSML document.
    private static string ToSsml(string text, VoiceSettings voiceSettings)
    {
        return "<speak version=\"1.0\" xmlns=\"http://www.w3.org/2001/10/synthesis\" xml:lang=\"en-US\">"
            + $"<voice name=\"{SecurityElement.Escape(voiceSettings.Voice)}\">"
            + $"<prosody rate=\"{ToRate(voiceSettings.Speed)}\">{SecurityElement.Escape(text)}</prosody>"
            + "</voice></speak>";
    }

    private static string ToRate(NarrationSpeed speed)
    {
        return speed switch
        {
            NarrationSpeed.Slow => "slow",
            NarrationSpeed.Fast => "fast",
            _ => "medium"
        };
    }
}
