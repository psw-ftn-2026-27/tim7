using Games.Domain.Xp;

namespace Games.Application.XpAccounts;

public interface IXpAccountRepository
{
    // Null when the user has not earned any XP yet.
    Task<XpAccount?> GetByUserAsync(Guid userId);
    void Add(XpAccount account);
}
