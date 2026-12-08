using Identity.Core.Users;
using Shared.Domain.Exceptions;

namespace Identity.Core.Profile;

public sealed class ProfileQueries
{
    private readonly IUserReadRepository _userReadRepository;

    public ProfileQueries(IUserReadRepository userReadRepository)
    {
        _userReadRepository = userReadRepository;
    }

    public async Task<ProfileDto> GetMyProfileAsync(Guid userId)
    {
        return await _userReadRepository.GetProfileAsync(userId)
            ?? throw new NotFoundException($"There is no user with ID {userId}.");
    }
}
