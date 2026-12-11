using Identity.Contracts;
using Identity.Core.Connections;
using Identity.Core.Following;
using Identity.Core.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Core;

public sealed class IdentityApi : IIdentityApi
{
    private const int MaxSearchResults = 10;

    private readonly UserManager<ApplicationUser> _userManager;
    private const int MaxFollowedUsers = 1000;

    private readonly IUserReadRepository _userReadRepository;
    private readonly IConnectionReadRepository _connectionReadRepository;

    public IdentityApi(
        UserManager<ApplicationUser> userManager,
        IUserReadRepository userReadRepository,
        IConnectionReadRepository connectionReadRepository)
    {
        _userManager = userManager;
        _userReadRepository = userReadRepository;
        _connectionReadRepository = connectionReadRepository;
    }

    public async Task<List<UserSummary>> GetFollowedUsersAsync(Guid userId)
    {
        // The following list carries no birth date or city, so the full summaries come from the users by their IDs.
        var followed = await _connectionReadRepository.GetFollowingAsync(userId, 1, MaxFollowedUsers);
        return await GetUsersByIdsAsync(followed.Items.Select(user => user.Id).ToList());
    }

    public async Task<List<UserSummary>> GetFollowersAsync(Guid userId)
    {
        var followers = await _connectionReadRepository.GetFollowersAsync(userId, 1, MaxFollowedUsers);
        return await GetUsersByIdsAsync(followers.Items.Select(user => user.Id).ToList());
    }

    public async Task<List<UserSummary>> GetMutualFollowsAsync(Guid userId)
    {
        var followed = await _connectionReadRepository.GetFollowingAsync(userId, 1, MaxFollowedUsers);
        return await GetUsersByIdsAsync(followed.Items.Where(user => user.IsMutual).Select(user => user.Id).ToList());
    }

    public async Task<List<FollowSuggestion>> GetSuggestionsAsync(Guid userId)
    {
        var suggestions = await _connectionReadRepository.GetSuggestionsAsync(userId, FollowingQueries.MaxSuggestions);
        return suggestions
            .Select(user => new FollowSuggestion(user.Id, user.Email, user.FirstName, user.LastName, user.MutualConnections))
            .ToList();
    }

    public async Task<UserSummaryPage> GetUsersAsync(int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var totalCount = await _userManager.Users.CountAsync();
        var items = await _userManager.Users
            .OrderBy(user => user.Email)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(user => new UserSummary(user.Id, user.Email!, user.FirstName, user.LastName,
                user.BirthDate != null ? user.BirthDate.Value : null,
                user.City != null ? user.City.Name : null))
            .ToListAsync();

        return new UserSummaryPage(items, totalCount);
    }

    public async Task<bool> UserExistsAsync(Guid userId)
    {
        return await _userManager.FindByIdAsync(userId.ToString()) is not null;
    }

    public async Task<UserSummary?> FindUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user is null
            ? null
            : new UserSummary(user.Id, user.Email!, user.FirstName, user.LastName, user.BirthDate?.Value, user.City?.Name);
    }

    public async Task<List<UserSummary>> GetUsersByIdsAsync(List<Guid> userIds)
    {
        return await _userManager.Users
            .Where(user => userIds.Contains(user.Id))
            .Select(user => new UserSummary(user.Id, user.Email!, user.FirstName, user.LastName,
                user.BirthDate != null ? user.BirthDate.Value : null,
                user.City != null ? user.City.Name : null))
            .ToListAsync();
    }

    // Searching by role needs the role tables, which UserManager does not query, so it goes through the read repository.
    public async Task<List<UserSummary>> SearchExplorersAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return [];
        }

        return await _userReadRepository.SearchExplorersAsync(username.Trim(), MaxSearchResults);
    }
}
