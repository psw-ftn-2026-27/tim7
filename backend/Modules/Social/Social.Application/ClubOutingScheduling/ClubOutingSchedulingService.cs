using Exploration.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.ClubOutings;
using Social.Application.Clubs;
using Social.Domain.ClubOutings;

namespace Social.Application.ClubOutingScheduling;

public sealed class ClubOutingSchedulingService
{
    private readonly IClubRepository _clubRepository;
    private readonly IClubOutingRepository _outingRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IUnitOfWork _unitOfWork;

    public ClubOutingSchedulingService(
        IClubRepository clubRepository,
        IClubOutingRepository outingRepository,
        IExplorationApi explorationApi,
        IUnitOfWork unitOfWork)
    {
        _clubRepository = clubRepository;
        _outingRepository = outingRepository;
        _explorationApi = explorationApi;
        _unitOfWork = unitOfWork;
    }

    // Whether the tour is published is decided by the club (P2); the service only finds the tour.
    public async Task<Guid> ScheduleAsync(Guid clubId, Guid userId, ScheduleOutingDto dto)
    {
        var club = await _clubRepository.GetByIdAsync(clubId)
            ?? throw new NotFoundException($"Club {clubId} does not exist.");
        var tour = await _explorationApi.GetTourForSaleAsync(dto.TourId)
            ?? throw new NotFoundException($"Tour {dto.TourId} does not exist.");

        var outing = club.ScheduleOuting(userId, tour.TourId, tour.IsPublished, dto.DepartureAt, DateTime.UtcNow);
        _outingRepository.Add(outing);
        await _unitOfWork.SaveChangesAsync();

        return outing.Id;
    }

    public async Task CancelAsync(Guid outingId, Guid userId)
    {
        var outing = await _outingRepository.GetByIdAsync(outingId)
            ?? throw new NotFoundException($"Outing {outingId} does not exist.");
        var club = await _clubRepository.GetByIdAsync(outing.ClubId)
            ?? throw new NotFoundException($"Club {outing.ClubId} does not exist.");

        ClubOutingOrganizer.Cancel(club, outing, userId, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }
}
