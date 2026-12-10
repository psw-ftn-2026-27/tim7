using Social.Domain.ClubOutings;

namespace Social.Application.ClubOutings;

public interface IClubOutingRepository
{
    Task<ClubOuting?> GetByIdAsync(Guid id);
    Task<List<ClubOuting>> GetFutureByClubAsync(Guid clubId, DateTime now);
    void Add(ClubOuting outing);
}
