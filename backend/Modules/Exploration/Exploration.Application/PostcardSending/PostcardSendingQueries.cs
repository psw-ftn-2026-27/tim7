using Exploration.Application.Postcards;
using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Domain.Postcards;
using Shared.Domain.Exceptions;

namespace Exploration.Application.PostcardSending;

public sealed class PostcardSendingQueries
{
    private readonly IPostcardReadRepository _postcardReadRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ITourExecutionRepository _tourExecutionRepository;
    private readonly PostcardMaker _postcardMaker;

    public PostcardSendingQueries(
        IPostcardReadRepository postcardReadRepository,
        ITourRepository tourRepository,
        ITourExecutionRepository tourExecutionRepository,
        PostcardMaker postcardMaker)
    {
        _postcardReadRepository = postcardReadRepository;
        _tourRepository = tourRepository;
        _tourExecutionRepository = tourExecutionRepository;
        _postcardMaker = postcardMaker;
    }

    // The condition and the first excerpt come from the domain, the same place that makes the postcard, so the rules live once.
    public async Task<PostcardDraftDto> GetPostcardDraftAsync(Guid tourId, Guid keyPointId, Guid touristId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId)
            ?? throw new NotFoundException($"Tour {tourId} does not exist.");
        var keyPoint = tour.KeyPoints.FirstOrDefault(keyPoint => keyPoint.Id == keyPointId)
            ?? throw new NotFoundException($"Key point {keyPointId} does not exist.");
        var executions = await _tourExecutionRepository.GetByTouristAndTourAsync(touristId, tour.Id);
        _postcardMaker.EnsureCanMake(touristId, tour, executions, keyPoint);

        return new PostcardDraftDto(
            keyPoint.Name,
            keyPoint.Image,
            new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude),
            keyPoint.Description,
            Excerpt.BeginningOf(keyPoint.Description).Text);
    }

    public async Task<PostcardDto> GetPostcardAsync(Guid id)
    {
        return await _postcardReadRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Postcard {id} does not exist.");
    }

    public Task<List<MyPostcardDto>> GetMyPostcardsAsync(Guid touristId)
    {
        return _postcardReadRepository.GetByTouristAsync(touristId);
    }
}
