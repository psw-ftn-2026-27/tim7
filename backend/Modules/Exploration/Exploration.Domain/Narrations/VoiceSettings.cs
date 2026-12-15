using Shared.Domain.Exceptions;

namespace Exploration.Domain.Narrations;

// The voice of the speech service and the speaking speed, chosen together by the author.
public sealed record VoiceSettings
{
    public string Voice { get; private init; }
    public NarrationSpeed Speed { get; private init; }

    private VoiceSettings()
    {
        Voice = null!;
    }

    public VoiceSettings(string voice, NarrationSpeed speed)
    {
        if (string.IsNullOrWhiteSpace(voice))
        {
            throw new DomainException("A narration requires a voice.");
        }
        if (!Enum.IsDefined(speed))
        {
            throw new DomainException("A narration speed must be slow, normal or fast.");
        }

        Voice = voice;
        Speed = speed;
    }
}
