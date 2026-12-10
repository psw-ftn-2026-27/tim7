using Exploration.Domain.Narrations;

namespace Exploration.Application.NarrationAuthoring;

public sealed record VoiceSettingsDto(string Voice, NarrationSpeed Speed);
