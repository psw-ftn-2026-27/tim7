using AutoMapper;
using Exploration.Contracts;
using Identity.Contracts;
using Payment.Application.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.WalletBrowsing;

public sealed class WalletBrowsingQueries
{
    private readonly IWalletRepository _walletRepository;
    private readonly IMapper _mapper;
    private readonly IIdentityApi _identityApi;
    private readonly IExplorationApi _explorationApi;

    public WalletBrowsingQueries(IWalletRepository walletRepository, IMapper mapper, IIdentityApi identityApi, IExplorationApi explorationApi)
    {
        _walletRepository = walletRepository;
        _mapper = mapper;
        _identityApi = identityApi;
        _explorationApi = explorationApi;
    }

    public async Task<WalletDto> GetMyWalletAsync(Guid userId)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId);
        if (wallet is null)
        {
            throw new NotFoundException("The user has no wallet.");
        }

        var walletDto = _mapper.Map<WalletDto>(wallet);

        var administratorIds = walletDto.Transactions
            .Where(transaction => transaction.AdministratorId is not null)
            .Select(transaction => transaction.AdministratorId!.Value)
            .Distinct()
            .ToList();
        var administrators = await _identityApi.GetUsersByIdsAsync(administratorIds);

        var transactions = walletDto.Transactions
            .Select(transaction => transaction with
            {
                AdministratorName = ToDisplayName(administrators.FirstOrDefault(user => user.Id == transaction.AdministratorId))
            })
            .ToList();

        var tours = await _explorationApi.GetToursByIdsAsync(walletDto.Reservations.Select(reservation => reservation.TourId).ToList());
        var reservations = walletDto.Reservations
            .Select(reservation => reservation with { TourName = tours.FirstOrDefault(tour => tour.TourId == reservation.TourId)?.Name })
            .ToList();

        return walletDto with { Transactions = transactions, Reservations = reservations };
    }

    private static string? ToDisplayName(UserSummary? user)
    {
        if (user is null)
        {
            return null;
        }

        return user.FirstName is null || user.LastName is null ? user.Email : $"{user.FirstName} {user.LastName}";
    }
}
