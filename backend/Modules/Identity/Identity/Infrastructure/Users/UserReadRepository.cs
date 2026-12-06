using Identity.Contracts;
using Identity.Core.Profile;
using Identity.Core.Users;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Users;

internal sealed class UserReadRepository : IUserReadRepository
{
    private readonly IdentityModuleDbContext _dbContext;

    public UserReadRepository(IdentityModuleDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<UserSummary>> SearchExplorersAsync(string username, int maxResults)
    {
        var normalizedUsername = username.ToUpperInvariant();

        return await _dbContext.Explorers()
            .Where(user => user.NormalizedUserName!.Contains(normalizedUsername))
            .OrderBy(user => user.UserName)
            .Take(maxResults)
            .Select(user => new UserSummary(user.Id, user.Email!, user.FirstName, user.LastName,
                user.BirthDate != null ? user.BirthDate.Value : null,
                user.City != null ? user.City.Name : null))
            .ToListAsync();
    }

    public Task<ProfileDto?> GetProfileAsync(Guid userId)
    {
        return _dbContext.Users
            .Where(user => user.Id == userId)
            .Select(user => new ProfileDto(user.Email!, user.FirstName, user.LastName,
                user.BirthDate != null ? user.BirthDate.Value : null,
                user.City != null ? user.City.Name : null))
            .FirstOrDefaultAsync();
    }
}
