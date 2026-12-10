using Shared.Domain;
using Social.Application.ClubOutingRegistration;
using Social.Application.ClubOutingScheduling;

namespace Social.Application.ClubOutings;

public interface IClubOutingReadRepository
{
    Task<PageResult<ClubOutingDto>> GetByClubAsync(Guid clubId, Guid userId, DateTime now, int page, int pageSize);
    Task<ClubOutingDetailsDto?> GetByIdAsync(Guid outingId, Guid userId);
}
