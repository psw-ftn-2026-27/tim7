using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Social.Application.ClubOutingScheduling;
using Social.Application.ClubOutings;

namespace Social.Infrastructure.Persistence.ClubOutings;

internal sealed class ClubOutingReadRepository : IClubOutingReadRepository
{
    private readonly SocialDbContext _dbContext;

    public ClubOutingReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Future outings come first, the nearest on top; past outings follow, the most recent on top.
    // Tour names are known only to Exploration, so ClubOutingSchedulingQueries fills them in.
    public async Task<PageResult<ClubOutingDto>> GetByClubAsync(Guid clubId, DateTime now, int page, int pageSize)
    {
        var outings = _dbContext.ClubOutings
            .Where(outing => outing.ClubId == clubId)
            .OrderBy(outing => outing.DepartureAt > now ? 0 : 1)
            .ThenBy(outing => outing.DepartureAt > now ? outing.DepartureAt : now)
            .ThenByDescending(outing => outing.DepartureAt)
            .ThenBy(outing => outing.Id);

        var totalCount = await outings.CountAsync();
        var items = await outings
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(outing => new ClubOutingDto(outing.Id, outing.TourId, string.Empty, outing.DepartureAt, outing.Status))
            .ToListAsync();

        return new PageResult<ClubOutingDto>(items, totalCount);
    }
}
