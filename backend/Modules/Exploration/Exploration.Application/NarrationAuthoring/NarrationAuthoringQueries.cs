using Exploration.Application.Narrations;
using Exploration.Application.Tours;
using Exploration.Domain.Narrations;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Application.NarrationAuthoring;

public sealed class NarrationAuthoringQueries
{
    // The speech service is asked for MP3 (see ITextToSpeech), so every recording and every voice preview has this type.
    private const string AudioContentType = "audio/mpeg";

    // P12: the voice preview always speaks this short English sentence (about 60 characters, so each preview costs little).
    private const string PreviewSentence = "Welcome to the tour. This is how your key points will sound.";

    private readonly ITourRepository _tourRepository;
    private readonly ITourNarrationRepository _narrationRepository;
    private readonly IAudioStore _audioStore;
    private readonly ITextToSpeech _textToSpeech;
    private readonly TourNarrator _tourNarrator;

    public NarrationAuthoringQueries(
        ITourRepository tourRepository,
        ITourNarrationRepository narrationRepository,
        IAudioStore audioStore,
        ITextToSpeech textToSpeech,
        TourNarrator tourNarrator)
    {
        _tourRepository = tourRepository;
        _narrationRepository = narrationRepository;
        _audioStore = audioStore;
        _textToSpeech = textToSpeech;
        _tourNarrator = tourNarrator;
    }

    // Current or outdated is derived by the aggregate (StateOf), so the tour and the narration are loaded instead of projected.
    public async Task<NarrationDto> GetNarrationAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetTourAsync(tourId);
        _tourNarrator.EnsureIsAuthor(tour, authorId);
        var narration = await _narrationRepository.GetByTourAsync(tour.Id);
        if (narration is null)
        {
            return new NarrationDto(false, null, []);
        }

        var keyPoints = tour.KeyPoints
            .Select(keyPoint => new KeyPointRecordingDto(
                keyPoint.Id,
                narration.StateOf(keyPoint.Id, keyPoint.Description),
                _tourNarrator.IsDescriptionTooLong(keyPoint)))
            .ToList();
        var voiceSettings = new VoiceSettingsDto(narration.VoiceSettings.Voice, narration.VoiceSettings.Speed);
        return new NarrationDto(true, voiceSettings, keyPoints);
    }

    public async Task<RecordingFileDto> GetRecordingAsync(Guid tourId, Guid keyPointId, Guid authorId)
    {
        var tour = await GetTourAsync(tourId);
        _tourNarrator.EnsureIsAuthor(tour, authorId);
        var narration = await _narrationRepository.GetByTourAsync(tour.Id)
            ?? throw new NotFoundException($"Tour {tourId} has no narration.");
        var recording = narration.Recordings.FirstOrDefault(recording => recording.KeyPointId == keyPointId)
            ?? throw new NotFoundException($"Key point {keyPointId} has no recording.");

        var content = await _audioStore.ReadAsync(recording.File);
        return new RecordingFileDto(content, AudioContentType);
    }

    // P12: every preview is one call to the speech service; nothing is stored and the narration is neither loaded nor changed.
    // Only the tour's author may preview (P9), whatever the tour's status.
    public async Task<RecordingFileDto> PreviewVoiceAsync(Guid tourId, Guid authorId, VoiceSettingsDto dto)
    {
        var tour = await GetTourAsync(tourId);
        _tourNarrator.EnsureIsAuthor(tour, authorId);

        var content = await _textToSpeech.SpeakAsync(PreviewSentence, new VoiceSettings(dto.Voice, dto.Speed));
        return new RecordingFileDto(content, AudioContentType);
    }

    private async Task<Tour> GetTourAsync(Guid tourId)
    {
        return await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
    }
}
