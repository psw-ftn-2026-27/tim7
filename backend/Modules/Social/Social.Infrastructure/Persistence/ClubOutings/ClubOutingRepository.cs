using Microsoft.EntityFrameworkCore;
using Social.Application.ClubOutings;
using Social.Domain.ClubOutings;

namespace Social.Infrastructure.Persistence.ClubOutings;

internal sealed class ClubOutingRepository : IClubOutingRepository
{
    private readonly SocialDbContext _dbContext;

    public ClubOutingRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ClubOuting?> GetByIdAsync(Guid id)
    {
        return _dbContext.ClubOutings.FirstOrDefaultAsync(outing => outing.Id == id);
    }

    public Task<List<ClubOuting>> GetFutureByClubAsync(Guid clubId, DateTime now)
    {
        return _dbContext.ClubOutings
            .Where(outing => outing.ClubId == clubId && outing.DepartureAt > now)
            .ToListAsync();
    }

    public void Add(ClubOuting outing)
    {
        _dbContext.ClubOutings.Add(outing);
    }
}
