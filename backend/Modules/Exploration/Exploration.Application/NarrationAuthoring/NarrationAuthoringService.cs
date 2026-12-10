using Exploration.Application.Narrations;
using Exploration.Application.Tours;
using Exploration.Domain.Narrations;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Application.NarrationAuthoring;

public sealed class NarrationAuthoringService
{
    private readonly ITourRepository _tourRepository;
    private readonly ITourNarrationRepository _narrationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITextToSpeech _textToSpeech;
    private readonly IAudioStore _audioStore;
    private readonly TourNarrator _tourNarrator;

    public NarrationAuthoringService(
        ITourRepository tourRepository,
        ITourNarrationRepository narrationRepository,
        IUnitOfWork unitOfWork,
        ITextToSpeech textToSpeech,
        IAudioStore audioStore,
        TourNarrator tourNarrator)
    {
        _tourRepository = tourRepository;
        _narrationRepository = narrationRepository;
        _unitOfWork = unitOfWork;
        _textToSpeech = textToSpeech;
        _audioStore = audioStore;
        _tourNarrator = tourNarrator;
    }

    public async Task EnableAsync(Guid tourId, Guid authorId, VoiceSettingsDto dto)
    {
        var tour = await GetTourAsync(tourId);
        var existingNarration = await _narrationRepository.GetByTourAsync(tour.Id);

        var narration = _tourNarrator.Enable(tour, authorId, existingNarration, new VoiceSettings(dto.Voice, dto.Speed));

        _narrationRepository.Add(narration);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ChangeVoiceAsync(Guid tourId, Guid authorId, VoiceSettingsDto dto)
    {
        var tour = await GetTourAsync(tourId);
        _tourNarrator.EnsureCanChange(tour, authorId);
        var narration = await GetNarrationAsync(tour.Id);

        narration.ChangeVoice(new VoiceSettings(dto.Voice, dto.Speed));
        await _unitOfWork.SaveChangesAsync();
    }

    // P6: the key points are sent one by one; each success is recorded at once, and the first refused call stops the run
    // without a retry. The recordings made before it are saved, the refused key point and those after it keep their state.
    // A missing key is not a refusal: its exception passes through, so nothing is saved.
    // The files of replaced recordings are deleted only after the save, so a failed save never leaves a recording without its file.
    public async Task<AudioGenerationDto> GenerateAudioAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetTourAsync(tourId);
        _tourNarrator.EnsureCanChange(tour, authorId);
        var narration = await GetNarrationAsync(tour.Id);
        var keyPoints = _tourNarrator.PointsToGenerate(tour, narration);

        var isCompleted = true;
        var replacedFiles = new List<string>();
        foreach (var keyPoint in keyPoints)
        {
            byte[] audio;
            try
            {
                audio = await _textToSpeech.SpeakAsync(keyPoint.Description, narration.VoiceSettings);
            }
            catch (HttpRequestException)
            {
                isCompleted = false;
                break;
            }

            var file = await _audioStore.SaveAsync(audio);
            var previousFile = narration.Record(keyPoint.Id, keyPoint.Description, narration.VoiceSettings, file, DateTime.UtcNow);
            if (previousFile is not null)
            {
                replacedFiles.Add(previousFile);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        foreach (var file in replacedFiles)
        {
            _audioStore.Delete(file);
        }
        return new AudioGenerationDto(isCompleted);
    }

    public async Task DisableAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetTourAsync(tourId);
        _tourNarrator.EnsureCanChange(tour, authorId);
        var narration = await GetNarrationAsync(tour.Id);

        var files = narration.Disable();
        _narrationRepository.Remove(narration);
        await _unitOfWork.SaveChangesAsync();
        foreach (var file in files)
        {
            _audioStore.Delete(file);
        }
    }

    private async Task<Tour> GetTourAsync(Guid tourId)
    {
        return await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
    }

    private async Task<TourNarration> GetNarrationAsync(Guid tourId)
    {
        return await _narrationRepository.GetByTourAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} has no narration.");
    }
}
