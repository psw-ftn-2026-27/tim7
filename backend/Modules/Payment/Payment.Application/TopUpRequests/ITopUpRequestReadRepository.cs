using Payment.Application.TopUpRequesting;

namespace Payment.Application.TopUpRequests;

public interface ITopUpRequestReadRepository
{
    Task<List<TopUpRequestDto>> GetByUserAsync(Guid userId);
}
