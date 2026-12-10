using Games.Application.XpProgress;
using Shared.Domain;

namespace Games.Application.XpAccounts;

public interface IXpAccountReadRepository
{
    // Newest gain first.
    Task<PageResult<XpGainDto>> GetGainsAsync(Guid userId, int page, int pageSize);
}
