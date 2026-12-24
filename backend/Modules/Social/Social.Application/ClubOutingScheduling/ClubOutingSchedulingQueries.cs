using Exploration.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;
using Social.Application.ClubOutings;
using Social.Application.Clubs;

namespace Social.Application.ClubOutingScheduling;

public sealed class ClubOutingSchedulingQueries
{
    private const string UnknownTourName = "Unknown tour";

    private readonly IClubOutingReadRepository _outingReadRepository;
    private readonly IClubRepository _clubRepository;
    private readonly IExplorationApi _explorationApi;

    public ClubOutingSchedulingQueries(
        IClubOutingReadRepository outingReadRepository,
        IClubRepository clubRepository,
        IExplorationApi explorationApi)
    {
        _outingReadRepository = outingReadRepository;
        _clubRepository = clubRepository;
        _explorationApi = explorationApi;
    }

    // Only the club's members (the owner and the moderators included) see its outings.
    public async Task<PageResult<ClubOutingDto>> GetByClubAsync(Guid clubId, Guid userId, int page, int pageSize)
    {
        var club = await _clubRepository.GetByIdAsync(clubId)
            ?? throw new NotFoundException($"Club {clubId} does not exist.");
        if (!club.IsMember(userId))
        {
            throw new DomainException("Only the members of a club see its outings.");
        }

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var outings = await _outingReadRepository.GetByClubAsync(clubId, userId, DateTime.UtcNow, page, pageSize);
        var tours = await _explorationApi.GetToursByIdsAsync(
            outings.Items.Select(outing => outing.TourId).Distinct().ToList());

        var items = outings.Items
            .Select(outing => outing with
            {
                TourName = tours.FirstOrDefault(tour => tour.TourId == outing.TourId)?.Name ?? UnknownTourName
            })
            .ToList();
        return new PageResult<ClubOutingDto>(items, outings.TotalCount);
    }

    public async Task<PageResult<PublishedTourDto>> SearchPublishedToursAsync(string? name, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var tours = await _explorationApi.GetPublishedToursAsync(name, page, pageSize);
        return new PageResult<PublishedTourDto>(
            tours.Items.Select(tour => new PublishedTourDto(tour.TourId, tour.Name)).ToList(),
            tours.TotalCount);
    }
}
