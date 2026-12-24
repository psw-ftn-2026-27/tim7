using Payment.Application.TopUpRequests;

namespace Payment.Application.TopUpRequesting;

public sealed class TopUpRequestingQueries
{
    private readonly ITopUpRequestReadRepository _requestReadRepository;

    public TopUpRequestingQueries(ITopUpRequestReadRepository requestReadRepository)
    {
        _requestReadRepository = requestReadRepository;
    }

    public Task<List<TopUpRequestDto>> GetMyRequestsAsync(Guid userId)
    {
        return _requestReadRepository.GetByUserAsync(userId);
    }
}
