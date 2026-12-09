using Games.Application.XpAccounts;
using Games.Domain.Xp;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Xp;

internal sealed class XpAccountRepository : IXpAccountRepository
{
    private readonly GamesDbContext _dbContext;

    public XpAccountRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<XpAccount?> GetByUserAsync(Guid userId)
    {
        return _dbContext.XpAccounts.FirstOrDefaultAsync(account => account.UserId == userId);
    }

    public void Add(XpAccount account)
    {
        _dbContext.XpAccounts.Add(account);
    }
}
