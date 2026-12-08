using Identity.Contracts;
using Identity.Core.Profile;

namespace Identity.Core.Users;

public interface IUserReadRepository
{
    Task<List<UserSummary>> SearchExplorersAsync(string username, int maxResults);
    Task<ProfileDto?> GetProfileAsync(Guid userId);
}
