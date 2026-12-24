namespace Identity.Contracts;

public interface IIdentityApi
{
    Task<UserSummaryPage> GetUsersAsync(int page, int pageSize);
    Task<bool> UserExistsAsync(Guid userId);
    Task<UserSummary?> FindUserByEmailAsync(string email);
    Task<List<UserSummary>> GetUsersByIdsAsync(List<Guid> userIds);
    Task<List<UserSummary>> SearchExplorersAsync(string username);
    // The users this user follows, that is, whose follow request they sent and the other accepted.
    Task<List<UserSummary>> GetFollowedUsersAsync(Guid userId);
    // The users who follow this user, that is, whose follow request this user accepted.
    Task<List<UserSummary>> GetFollowersAsync(Guid userId);
    // The users this user follows and who follow this user back.
    Task<List<UserSummary>> GetMutualFollowsAsync(Guid userId);
    // The people suggested for this user to follow, the same list as on the user's screen, most mutual connections first.
    Task<List<FollowSuggestion>> GetSuggestionsAsync(Guid userId);
}
