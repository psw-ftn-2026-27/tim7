using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Social.Application.BlogReading;
using Social.Application.ClubInvitations;
using Social.Application.ClubMembership;
using Social.Application.Clubs;
using Social.Domain.Clubs;

namespace Social.Infrastructure.Persistence.Clubs;

internal sealed class ClubReadRepository : IClubReadRepository
{
    private readonly SocialDbContext _dbContext;

    public ClubReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ClubDto?> GetByIdAsync(Guid id)
    {
        return ProjectToDtos(_dbContext.Clubs.Where(club => club.Id == id)).FirstOrDefaultAsync();
    }

    public Task<List<ClubDto>> GetByOwnerAsync(Guid ownerId)
    {
        return ProjectToDtos(_dbContext.Clubs.Where(club => club.OwnerId == ownerId)).ToListAsync();
    }

    public async Task<PageResult<ClubDto>> GetAllAsync(int page, int pageSize)
    {
        var all = _dbContext.Clubs
            .OrderBy(club => club.Name)
            .ThenBy(club => club.Id);

        var totalCount = await all.CountAsync();
        var items = await ProjectToDtos(all)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<ClubDto>(items, totalCount);
    }

    // Projects what the club page shows. Whether the caller is a member and may see the
    // pending requests is decided by the Club aggregate in ClubMembershipQueries.
    public async Task<ClubMembershipDto?> GetMembershipByIdAsync(Guid id)
    {
        var club = await _dbContext.Clubs
            .Where(club => club.Id == id)
            .Select(club => new ClubMembershipDto(
                club.Id,
                club.OwnerId,
                club.Name,
                club.Description,
                club.Images,
                club.Status,
                club.Members
                    .OrderBy(member => member.UserId)
                    .Select(member => new ClubMemberDto(member.UserId, member.Role))
                    .ToList(),
                MembershipState.None,
                null,
                club.JoinRequests.Select(request => request.UserId).ToList(),
                club.Invitations
                    .OrderBy(invitation => invitation.UserId)
                    .Select(invitation => new ClubInvitationDto(invitation.UserId, null))
                    .ToList()))
            .FirstOrDefaultAsync();
        if (club is null)
        {
            return null;
        }

        return club with { Members = [new ClubMemberDto(club.OwnerId, ClubRole.Owner), .. club.Members] };
    }

    public Task<List<MyInvitationDto>> GetInvitationsOfUserAsync(Guid userId)
    {
        return _dbContext.Clubs
            .Where(club => club.Invitations.Any(invitation => invitation.UserId == userId))
            .OrderBy(club => club.Name)
            .ThenBy(club => club.Id)
            .Select(club => new MyInvitationDto(club.Id, club.Name))
            .ToListAsync();
    }

    // Members hold only accepted users, so pending join requests and invitations never make a club shared.
    public async Task<List<SharedClubDto>> GetSharedActiveClubsAsync(Guid readerId, List<Guid> userIds)
    {
        var clubmates = await GetClubmatesAsync(readerId);
        return clubmates.Where(clubmate => userIds.Contains(clubmate.UserId)).ToList();
    }

    public async Task<List<SharedClubDto>> GetClubmatesAsync(Guid readerId)
    {
        var readersClubs = await _dbContext.Clubs
            .Where(club => club.Status == ClubStatus.Active)
            .Where(club => club.OwnerId == readerId || club.Members.Any(member => member.UserId == readerId))
            .OrderBy(club => club.Name)
            .ThenBy(club => club.Id)
            .Select(club => new
            {
                club.Name,
                club.OwnerId,
                MemberIds = club.Members.Select(member => member.UserId).ToList()
            })
            .ToListAsync();

        return readersClubs
            .SelectMany(club => club.MemberIds.Append(club.OwnerId)
                .Where(userId => userId != readerId)
                .Distinct()
                .Select(userId => new SharedClubDto(userId, club.Name)))
            .ToList();
    }

    private static IQueryable<ClubDto> ProjectToDtos(IQueryable<Club> clubs)
    {
        return clubs
            .Select(club => new ClubDto(
                club.Id,
                club.OwnerId,
                club.Name,
                club.Description,
                club.Images,
                club.Status));
    }
}
