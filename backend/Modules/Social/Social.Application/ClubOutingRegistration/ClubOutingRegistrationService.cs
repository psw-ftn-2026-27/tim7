using Exploration.Contracts;
using Payment.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.ClubOutings;
using Social.Application.Clubs;
using Social.Domain.ClubOutings;

namespace Social.Application.ClubOutingRegistration;

public sealed class ClubOutingRegistrationService
{
    private readonly IClubOutingRepository _outingRepository;
    private readonly IClubRepository _clubRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IPaymentApi _paymentApi;
    private readonly IUnitOfWork _unitOfWork;

    public ClubOutingRegistrationService(
        IClubOutingRepository outingRepository,
        IClubRepository clubRepository,
        IExplorationApi explorationApi,
        IPaymentApi paymentApi,
        IUnitOfWork unitOfWork)
    {
        _outingRepository = outingRepository;
        _clubRepository = clubRepository;
        _explorationApi = explorationApi;
        _paymentApi = paymentApi;
        _unitOfWork = unitOfWork;
    }

    // Whether the user may go on the tour is decided by the domain (P8); a tour that Exploration
    // does not know counts as not free.
    public async Task RegisterAsync(Guid outingId, Guid userId)
    {
        var outing = await GetOutingAsync(outingId);
        var club = await _clubRepository.GetByIdAsync(outing.ClubId)
            ?? throw new NotFoundException($"Club {outing.ClubId} does not exist.");
        var tour = await _explorationApi.GetTourForSaleAsync(outing.TourId);
        var hasPurchased = await _paymentApi.HasPurchasedAsync(userId, outing.TourId);

        ClubOutingOrganizer.Register(club, outing, userId, tour?.IsFree == true, hasPurchased, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UnregisterAsync(Guid outingId, Guid userId)
    {
        var outing = await GetOutingAsync(outingId);

        outing.Unregister(userId, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<ClubOuting> GetOutingAsync(Guid outingId)
    {
        return await _outingRepository.GetByIdAsync(outingId)
            ?? throw new NotFoundException($"Outing {outingId} does not exist.");
    }
}
