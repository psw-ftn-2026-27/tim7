using Shared.Domain;
using Social.Application.BlogReading;
using Social.Application.ClubInvitations;
using Social.Application.ClubMembership;

namespace Social.Application.Clubs;

public interface IClubReadRepository
{
    Task<ClubDto?> GetByIdAsync(Guid id);
    Task<List<ClubDto>> GetByOwnerAsync(Guid ownerId);
    Task<PageResult<ClubDto>> GetAllAsync(int page, int pageSize);
    Task<ClubMembershipDto?> GetMembershipByIdAsync(Guid id);
    Task<List<MyInvitationDto>> GetInvitationsOfUserAsync(Guid userId);
    Task<List<SharedClubDto>> GetSharedActiveClubsAsync(Guid readerId, List<Guid> userIds);
    // Everyone who shares an active club with the reader, the reader excluded.
    Task<List<SharedClubDto>> GetClubmatesAsync(Guid readerId);
}
