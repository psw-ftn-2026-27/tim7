using Games.Application.XpAccounts;
using Games.Application.XpProgress;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Games.Infrastructure.Persistence.Xp;

internal sealed class XpAccountReadRepository : IXpAccountReadRepository
{
    private readonly GamesDbContext _dbContext;

    public XpAccountReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PageResult<XpGainDto>> GetGainsAsync(Guid userId, int page, int pageSize)
    {
        var gains = _dbContext.XpAccounts
            .Where(account => account.UserId == userId)
            .SelectMany(account => account.Gains);

        var totalCount = await gains.CountAsync();
        var items = await gains
            .OrderByDescending(gain => gain.GainedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(gain => new XpGainDto(gain.Source, gain.Amount, gain.GainedAt))
            .ToListAsync();

        return new PageResult<XpGainDto>(items, totalCount);
    }
}
