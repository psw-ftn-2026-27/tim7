namespace Identity.Core.Users;

public interface IUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(Guid userId);
}
