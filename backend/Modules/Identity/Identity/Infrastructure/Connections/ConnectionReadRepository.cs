using Identity.Core;
using Identity.Core.Connections;
using Identity.Core.Following;
using Identity.Infrastructure.Users;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Identity.Infrastructure.Connections;

internal sealed class ConnectionReadRepository : IConnectionReadRepository
{
    private readonly IdentityModuleDbContext _dbContext;
    private readonly FollowGraph _followGraph;

    public ConnectionReadRepository(IdentityModuleDbContext dbContext, FollowGraph followGraph)
    {
        _dbContext = dbContext;
        _followGraph = followGraph;
    }

    public async Task<PageResult<FoundUserDto>> SearchUsersAsync(Guid userId, string email, int page, int pageSize)
    {
        var found = FindOtherExplorers(userId, email);

        var totalCount = await found.CountAsync();
        var items = await WithRelationship(found, userId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<FoundUserDto>(items, totalCount);
    }

    private IQueryable<ApplicationUser> FindOtherExplorers(Guid userId, string email)
    {
        var normalizedEmail = email.ToUpperInvariant();

        return _dbContext.Explorers()
            .Where(user => user.Id != userId
                && user.NormalizedEmail!.Contains(normalizedEmail))
            .OrderBy(user => user.Email);
    }

    private IQueryable<FoundUserDto> WithRelationship(IQueryable<ApplicationUser> users, Guid userId)
    {
        var sentRequests = _dbContext.Set<FollowRequest>().Where(request => request.SenderId == userId);

        return users.Select(user => new FoundUserDto(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName,
            sentRequests.Any(request => request.RecipientId == user.Id && request.Status == FollowRequestStatus.Accepted)
                ? RelationshipStatus.Following
                : sentRequests.Any(request => request.RecipientId == user.Id && request.Status == FollowRequestStatus.Pending)
                    ? RelationshipStatus.Pending
                    : RelationshipStatus.None));
    }

    public async Task<FollowRequestsDto> GetRequestsAsync(Guid userId)
    {
        var requests = _dbContext.Set<FollowRequest>();

        var received = await requests
            .Where(request => request.RecipientId == userId && request.Status == FollowRequestStatus.Pending)
            .Join(_dbContext.Users, request => request.SenderId, user => user.Id,
                (request, user) => new { request.Status, user.Id, user.Email, user.FirstName, user.LastName })
            .OrderBy(row => row.Email)
            .Select(row => new FollowRequestDto(row.Id, row.Email!, row.FirstName, row.LastName, row.Status))
            .ToListAsync();

        var sent = await requests
            .Where(request => request.SenderId == userId)
            .Join(_dbContext.Users, request => request.RecipientId, user => user.Id,
                (request, user) => new { request.Status, user.Id, user.Email, user.FirstName, user.LastName })
            .OrderBy(row => row.Email)
            .Select(row => new FollowRequestDto(row.Id, row.Email!, row.FirstName, row.LastName, row.Status))
            .ToListAsync();

        return new FollowRequestsDto(received, sent);
    }

    public async Task<PageResult<UserDto>> GetFollowersAsync(Guid userId, int page, int pageSize)
    {
        var followers = await _followGraph.GetFollowersAsync(userId);
        return await ToPageAsync(followers, page, pageSize);
    }

    public async Task<PageResult<UserDto>> GetFollowingAsync(Guid userId, int page, int pageSize)
    {
        var followed = await _followGraph.GetFollowingAsync(userId);
        return await ToPageAsync(followed, page, pageSize);
    }

    public Task<FollowCountsDto> GetFollowCountsAsync(Guid userId)
    {
        return _followGraph.GetFollowCountsAsync(userId);
    }

    public async Task<List<SuggestedUserDto>> GetSuggestionsAsync(Guid userId, int limit)
    {
        // Pending and rejected requests live only in PostgreSQL, so the graph is told whom to leave out.
        var requestedUserIds = await _dbContext.Set<FollowRequest>()
            .Where(request => request.SenderId == userId
                && (request.Status == FollowRequestStatus.Pending || request.Status == FollowRequestStatus.Rejected))
            .Select(request => request.RecipientId)
            .ToListAsync();

        var suggestions = await _followGraph.GetSuggestionsAsync(userId, requestedUserIds, limit);

        var suggestedUserIds = suggestions.Select(suggestion => suggestion.UserId).ToList();
        var users = await _dbContext.Explorers()
            .Where(user => suggestedUserIds.Contains(user.Id))
            .Select(user => new { user.Id, user.Email, user.FirstName, user.LastName })
            .ToListAsync();

        // The graph decides the order, so the names are joined onto its list.
        return suggestions
            .Join(users, suggestion => suggestion.UserId, user => user.Id,
                (suggestion, user) => new SuggestedUserDto(
                    user.Id, user.Email!, user.FirstName, user.LastName, suggestion.MutualConnections))
            .ToList();
    }

    // The graph knows who follows whom; the names and e-mails, and so the order of the page, come from the users.
    private async Task<PageResult<UserDto>> ToPageAsync(List<(Guid UserId, bool IsMutual)> follows, int page, int pageSize)
    {
        var userIds = follows.Select(follow => follow.UserId).ToList();
        var mutualUserIds = follows.Where(follow => follow.IsMutual).Select(follow => follow.UserId).ToList();
        var users = _dbContext.Users.Where(user => userIds.Contains(user.Id));

        var totalCount = await users.CountAsync();
        var items = await users
            .OrderBy(user => user.Email)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(user => new UserDto(user.Id, user.Email!, user.FirstName, user.LastName, mutualUserIds.Contains(user.Id)))
            .ToListAsync();

        return new PageResult<UserDto>(items, totalCount);
    }
}
