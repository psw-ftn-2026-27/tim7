using Games.Application.XpAccounts;
using Games.Domain.Xp;
using Shared.Domain;

namespace Games.Application.XpProgress;

public sealed class XpProgressQueries
{
    private const int MaxPageSize = 100;

    private readonly IXpAccountRepository _accountRepository;
    private readonly IXpAccountReadRepository _accountReadRepository;

    public XpProgressQueries(IXpAccountRepository accountRepository, IXpAccountReadRepository accountReadRepository)
    {
        _accountRepository = accountRepository;
        _accountReadRepository = accountReadRepository;
    }

    // A user without an account gets the overview of an empty one; the account is not saved.
    public async Task<XpOverviewDto> GetOverviewAsync(Guid userId)
    {
        var account = await _accountRepository.GetByUserAsync(userId) ?? new XpAccount(userId);

        return new XpOverviewDto(
            account.TotalXp,
            account.CurrentTitle,
            account.XpToNextTitle,
            account.FirstGainAt,
            account.EarnedTitles.Select(earned => new EarnedTitleDto(earned.Title, earned.EarnedAt)).ToList());
    }

    public Task<PageResult<XpGainDto>> GetXpHistoryAsync(Guid userId, int page, int pageSize)
    {
        return _accountReadRepository.GetGainsAsync(userId, Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize));
    }
}
