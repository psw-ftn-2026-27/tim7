namespace Exploration.Application.NarrationAuthoring;

// False when the speech service refused a call; the states of the key points come from reloading the narration.
public sealed record AudioGenerationDto(bool IsCompleted);
