using Exploration.Application.Narrations;
using Exploration.Application.Tours;
using Exploration.Domain.Narrations;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Application.NarrationAuthoring;

public sealed class NarrationAuthoringQueries
{
    // The speech service is asked for MP3 (see ITextToSpeech), so every recording has this type.
    private const string RecordingContentType = "audio/mpeg";

    private readonly ITourRepository _tourRepository;
    private readonly ITourNarrationRepository _narrationRepository;
    private readonly IAudioStore _audioStore;
    private readonly TourNarrator _tourNarrator;

    public NarrationAuthoringQueries(
        ITourRepository tourRepository,
        ITourNarrationRepository narrationRepository,
        IAudioStore audioStore,
        TourNarrator tourNarrator)
    {
        _tourRepository = tourRepository;
        _narrationRepository = narrationRepository;
        _audioStore = audioStore;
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
        return new RecordingFileDto(content, RecordingContentType);
    }

    private async Task<Tour> GetTourAsync(Guid tourId)
    {
        return await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
    }
}
