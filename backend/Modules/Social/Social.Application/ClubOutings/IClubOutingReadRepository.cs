using Shared.Domain;
using Social.Application.ClubOutingRegistration;

namespace Social.Application.ClubOutings;

public interface IClubOutingReadRepository
{
    Task<PageResult<ClubOutingDto>> GetByClubAsync(Guid clubId, Guid userId, DateTime now, int page, int pageSize);
    Task<List<ClubOutingDto>> GetByClubBetweenAsync(Guid clubId, Guid userId, DateTime from, DateTime to);
    Task<ClubOutingDetailsDto?> GetByIdAsync(Guid outingId, Guid userId);
}
