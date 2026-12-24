using Identity.Core;
using Identity.Core.Users;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Users;

internal sealed class UserRepository : IUserRepository
{
    private readonly IdentityModuleDbContext _dbContext;

    public UserRepository(IdentityModuleDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ApplicationUser?> GetByIdAsync(Guid userId)
    {
        return _dbContext.Users.FirstOrDefaultAsync(user => user.Id == userId);
    }
}
