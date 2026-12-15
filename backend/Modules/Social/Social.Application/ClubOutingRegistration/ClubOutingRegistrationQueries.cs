using Exploration.Contracts;
using Identity.Contracts;
using Payment.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.ClubOutings;
using Social.Application.Clubs;
using Social.Domain.ClubOutings;

namespace Social.Application.ClubOutingRegistration;

public sealed class ClubOutingRegistrationQueries
{
    private const string UnknownTourName = "Unknown tour";

    private readonly IClubOutingReadRepository _outingReadRepository;
    private readonly IClubRepository _clubRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IPaymentApi _paymentApi;
    private readonly IIdentityApi _identityApi;

    public ClubOutingRegistrationQueries(
        IClubOutingReadRepository outingReadRepository,
        IClubRepository clubRepository,
        IExplorationApi explorationApi,
        IPaymentApi paymentApi,
        IIdentityApi identityApi)
    {
        _outingReadRepository = outingReadRepository;
        _clubRepository = clubRepository;
        _explorationApi = explorationApi;
        _paymentApi = paymentApi;
        _identityApi = identityApi;
    }

    // Only the club's members (the owner and the moderators included) see its outing.
    // A tour that Exploration does not know counts as not free.
    public async Task<ClubOutingDetailsDto> GetOutingAsync(Guid outingId, Guid userId)
    {
        var outing = await _outingReadRepository.GetByIdAsync(outingId, userId)
            ?? throw new NotFoundException($"Outing {outingId} does not exist.");
        var club = await _clubRepository.GetByIdAsync(outing.ClubId)
            ?? throw new NotFoundException($"Club {outing.ClubId} does not exist.");
        if (!club.IsMember(userId))
        {
            throw new DomainException("Only the members of a club see its outing.");
        }

        var tour = await _explorationApi.GetTourForSaleAsync(outing.TourId);
        var hasPurchased = await _paymentApi.HasPurchasedAsync(userId, outing.TourId);
        var users = await _identityApi.GetUsersByIdsAsync(
            outing.Registrants.Select(registrant => registrant.UserId).ToList());

        var registrants = outing.Registrants
            .Select(registrant => registrant with
            {
                Email = users.FirstOrDefault(user => user.Id == registrant.UserId)?.Email
            })
            .ToList();
        return outing with
        {
            TourName = tour?.Name ?? UnknownTourName,
            HasTour = ClubOutingOrganizer.CanJoinTour(tour?.IsFree == true, hasPurchased),
            Registrants = registrants
        };
    }
}
