using Exploration.Application.NarrationAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/tours/{tourId:guid}/narration")]
[Authorize(Roles = "explorer")]
public sealed class NarrationAuthoringController : ControllerBase
{
    private readonly NarrationAuthoringService _authoringService;
    private readonly NarrationAuthoringQueries _authoringQueries;

    public NarrationAuthoringController(
        NarrationAuthoringService authoringService,
        NarrationAuthoringQueries authoringQueries)
    {
        _authoringService = authoringService;
        _authoringQueries = authoringQueries;
    }

    [HttpGet]
    public async Task<ActionResult<NarrationDto>> GetNarration(Guid tourId)
    {
        return await _authoringQueries.GetNarrationAsync(tourId, User.GetUserId());
    }

    [HttpPost]
    public async Task<ActionResult> Enable(Guid tourId, VoiceSettingsDto dto)
    {
        await _authoringService.EnableAsync(tourId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPut("voice")]
    public async Task<ActionResult> ChangeVoice(Guid tourId, VoiceSettingsDto dto)
    {
        await _authoringService.ChangeVoiceAsync(tourId, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpPost("generate")]
    public async Task<ActionResult<AudioGenerationDto>> GenerateAudio(Guid tourId)
    {
        return await _authoringService.GenerateAudioAsync(tourId, User.GetUserId());
    }

    [HttpDelete]
    public async Task<ActionResult> Disable(Guid tourId)
    {
        await _authoringService.DisableAsync(tourId, User.GetUserId());
        return NoContent();
    }

    // Returns the file instead of a DTO; the frontend loads it through HttpClient as a blob, so the token is sent.
    [HttpGet("key-points/{keyPointId:guid}/recording")]
    [Produces("audio/mpeg")]
    public async Task<FileContentResult> GetRecording(Guid tourId, Guid keyPointId)
    {
        var recording = await _authoringQueries.GetRecordingAsync(tourId, keyPointId, User.GetUserId());
        return File(recording.Content, recording.ContentType);
    }

    // A query, so the voice and speed come in the query string (e.g. ?voice=en-US-GuyNeural&speed=Fast); returns the file like GetRecording.
    [HttpGet("voice/preview")]
    [Produces("audio/mpeg")]
    public async Task<FileContentResult> PreviewVoice(Guid tourId, [FromQuery] VoiceSettingsDto dto)
    {
        var preview = await _authoringQueries.PreviewVoiceAsync(tourId, User.GetUserId(), dto);
        return File(preview.Content, preview.ContentType);
    }
}
