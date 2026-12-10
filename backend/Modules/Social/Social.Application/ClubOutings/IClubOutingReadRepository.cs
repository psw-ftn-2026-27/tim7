using Shared.Domain;
using Social.Application.ClubOutingScheduling;

namespace Social.Application.ClubOutings;

public interface IClubOutingReadRepository
{
    Task<PageResult<ClubOutingDto>> GetByClubAsync(Guid clubId, DateTime now, int page, int pageSize);
}
