using AutoMapper;
using Exploration.Application.Chats;
using Exploration.Application.Narrations;
using Exploration.Application.Tours;
using Exploration.Domain.Narrations;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourAuthoring;

public sealed class TourAuthoringService
{
    private readonly ITourRepository _tourRepository;
    private readonly IChatRepository _chatRepository;
    private readonly ITourNarrationRepository _narrationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly TourNarrator _tourNarrator;

    public TourAuthoringService(
        ITourRepository tourRepository,
        IChatRepository chatRepository,
        ITourNarrationRepository narrationRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        TourNarrator tourNarrator)
    {
        _tourRepository = tourRepository;
        _chatRepository = chatRepository;
        _narrationRepository = narrationRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tourNarrator = tourNarrator;
    }

    public async Task<TourDto> CreateAsync(Guid authorId, CreateTourDto dto)
    {
        var recommendedGroupSize = new RecommendedGroupSize(dto.RecommendedGroupSize.From, dto.RecommendedGroupSize.To);
        var originZone = dto.OriginZone is null ? null : new QueryZone(dto.OriginZone.Row, dto.OriginZone.Column);
        var tour = new Tour(authorId, dto.Name, dto.Description, dto.Difficulty, dto.Tags, recommendedGroupSize, originZone);

        _tourRepository.Add(tour);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TourDto>(tour);
    }

    public async Task AddTransportTimeAsync(Guid tourId, Guid authorId, TransportTimeDto dto)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.AddTransportTime(dto.Transport, dto.Minutes);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task PublishAsync(Guid tourId, Guid authorId, TourPriceDto dto)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);
        var price = new TourPrice(dto.IsFree, dto.Amount);
        var narration = await _narrationRepository.GetByTourAsync(tour.Id);

        _tourNarrator.EnsureReadyForPublishing(tour, narration);
        tour.Publish(price);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ArchiveAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);

        tour.Archive();
        var chat = await _chatRepository.GetByContextAsync(tour.ChatContext);
        chat?.Lock();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReactivateAsync(Guid tourId, Guid authorId)
    {
        var tour = await GetOwnedTourAsync(tourId, authorId);
        var narration = await _narrationRepository.GetByTourAsync(tour.Id);

        _tourNarrator.EnsureReadyForPublishing(tour, narration);
        tour.Reactivate();
        var chat = await _chatRepository.GetByContextAsync(tour.ChatContext);
        chat?.Unlock();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Tour> GetOwnedTourAsync(Guid tourId, Guid authorId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);
        if (tour is null || tour.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }
        return tour;
    }
}
