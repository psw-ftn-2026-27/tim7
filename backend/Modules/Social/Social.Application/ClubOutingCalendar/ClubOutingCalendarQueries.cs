using Exploration.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.ClubOutings;
using Social.Application.Clubs;

namespace Social.Application.ClubOutingCalendar;

public sealed class ClubOutingCalendarQueries
{
    private const string UnknownTourName = "Unknown tour";

    // A month plus a day, because a change to or from summer time moves a local month's bounds by an hour.
    private static readonly TimeSpan LongestRange = TimeSpan.FromDays(32);

    private readonly IClubOutingReadRepository _outingReadRepository;
    private readonly IClubRepository _clubRepository;
    private readonly IExplorationApi _explorationApi;

    public ClubOutingCalendarQueries(
        IClubOutingReadRepository outingReadRepository,
        IClubRepository clubRepository,
        IExplorationApi explorationApi)
    {
        _outingReadRepository = outingReadRepository;
        _clubRepository = clubRepository;
        _explorationApi = explorationApi;
    }

    // Only the club's members (the owner and the moderators included) see its calendar.
    // The client sends the start and the end of the month in the viewer's local time, as UTC instants,
    // so an outing near midnight lands in the viewer's month. One month of a club is small, so it is not paged.
    public async Task<List<ClubOutingDto>> GetMonthAsync(Guid clubId, Guid userId, DateTime from, DateTime to)
    {
        var club = await _clubRepository.GetByIdAsync(clubId)
            ?? throw new NotFoundException($"Club {clubId} does not exist.");
        if (!club.IsMember(userId))
        {
            throw new DomainException("Only the members of a club see its outings.");
        }

        // Like a clamped page size, the range is cut to one month, so the list cannot grow without limit.
        if (to - from > LongestRange)
        {
            to = from + LongestRange;
        }

        var outings = await _outingReadRepository.GetByClubBetweenAsync(clubId, userId, from, to);
        var tours = await _explorationApi.GetToursByIdsAsync(
            outings.Select(outing => outing.TourId).Distinct().ToList());

        return outings
            .Select(outing => outing with
            {
                TourName = tours.FirstOrDefault(tour => tour.TourId == outing.TourId)?.Name ?? UnknownTourName
            })
            .ToList();
    }
}
