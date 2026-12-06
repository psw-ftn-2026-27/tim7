using Identity.Core.Users;
using Shared.Domain.Exceptions;

namespace Identity.Core.Profile;

public sealed class ProfileService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProfileService(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException($"There is no user with ID {userId}.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        user.UpdateProfile(dto.FirstName, dto.LastName, new BirthDate(dto.BirthDate, today), new City(dto.City));
        await _unitOfWork.SaveChangesAsync();
    }
}
