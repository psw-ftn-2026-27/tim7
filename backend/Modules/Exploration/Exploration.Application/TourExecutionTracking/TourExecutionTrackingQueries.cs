using Exploration.Application.Narrations;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.Narrations;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourExecutionTracking;

public sealed class TourExecutionTrackingQueries
{
    // The speech service is asked for MP3 (see ITextToSpeech), so every recording has this type.
    private const string RecordingContentType = "audio/mpeg";

    private readonly ITourExecutionReadRepository _tourExecutionReadRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourNarrationRepository _narrationRepository;
    private readonly IAudioStore _audioStore;
    private readonly NarrationListening _narrationListening;

    public TourExecutionTrackingQueries(
        ITourExecutionReadRepository tourExecutionReadRepository,
        ITourExecutionRepository tourExecutionRepository,
        ITourRepository tourRepository,
        ITourNarrationRepository narrationRepository,
        IAudioStore audioStore,
        NarrationListening narrationListening)
    {
        _tourExecutionReadRepository = tourExecutionReadRepository;
        _tourExecutionRepository = tourExecutionRepository;
        _tourRepository = tourRepository;
        _narrationRepository = narrationRepository;
        _audioStore = audioStore;
        _narrationListening = narrationListening;
    }

    public async Task<MyActiveTourExecutionDto> GetActiveAsync(Guid touristId)
    {
        var execution = await _tourExecutionReadRepository.GetActiveByTouristAsync(touristId);

        return new MyActiveTourExecutionDto(execution);
    }

    public Task<List<DiscoveredSecretDto>> GetDiscoveredSecretsAsync(Guid tourId, Guid touristId)
    {
        return _tourExecutionReadRepository.GetDiscoveredSecretsAsync(tourId, touristId);
    }

    // P1 is checked on the whole tour, not per key point: every recording is served so the page can load them ahead,
    // and the page offers only the completed key points (P3).
    public async Task<RecordingFileDto> GetKeyPointRecordingAsync(Guid tourId, Guid keyPointId, Guid userId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
        var touristExecutions = await _tourExecutionRepository.GetByTouristAndTourAsync(userId, tour.Id);
        _narrationListening.EnsureCanListen(tour, touristExecutions, userId);
        var narration = await _narrationRepository.GetByTourAsync(tour.Id)
            ?? throw new NotFoundException($"Tour {tourId} has no narration.");
        var recording = narration.Recordings.FirstOrDefault(recording => recording.KeyPointId == keyPointId)
            ?? throw new NotFoundException($"Key point {keyPointId} has no recording.");

        var content = await _audioStore.ReadAsync(recording.File);
        return new RecordingFileDto(content, RecordingContentType);
    }
}
