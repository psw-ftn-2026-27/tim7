using Payment.Application.TopUpRequesting;
using Payment.Application.TopUpReviewing;

namespace Payment.Application.TopUpRequests;

public interface ITopUpRequestReadRepository
{
    Task<List<TopUpRequestDto>> GetByUserAsync(Guid userId);
    Task<List<PendingTopUpRequestDto>> GetPendingAsync();
}
