using Identity.Contracts;
using Payment.Application.TopUpRequests;

namespace Payment.Application.TopUpReviewing;

public sealed class TopUpReviewingQueries
{
    private readonly ITopUpRequestReadRepository _requestReadRepository;
    private readonly IIdentityApi _identityApi;

    public TopUpReviewingQueries(ITopUpRequestReadRepository requestReadRepository, IIdentityApi identityApi)
    {
        _requestReadRepository = requestReadRepository;
        _identityApi = identityApi;
    }

    public async Task<List<PendingTopUpRequestDto>> GetPendingRequestsAsync()
    {
        var requests = await _requestReadRepository.GetPendingAsync();

        var userIds = requests.Select(request => request.UserId).Distinct().ToList();
        var users = await _identityApi.GetUsersByIdsAsync(userIds);

        return requests
            .Select(request => request with
            {
                UserName = ToDisplayName(users.FirstOrDefault(user => user.Id == request.UserId))
            })
            .ToList();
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
