using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Social.Application.ClubOutingRegistration;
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
    public async Task<PageResult<ClubOutingDto>> GetByClubAsync(Guid clubId, Guid userId, DateTime now, int page, int pageSize)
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
            .Select(outing => new ClubOutingDto(
                outing.Id,
                outing.TourId,
                string.Empty,
                outing.DepartureAt,
                outing.Status,
                outing.Registrations.Count,
                outing.Registrations.Any(registration => registration.UserId == userId)))
            .ToListAsync();

        return new PageResult<ClubOutingDto>(items, totalCount);
    }

    // Outings departing from "from" (inclusive) up to "to" (exclusive), the earliest first.
    // Tour names are known only to Exploration, so ClubOutingCalendarQueries fills them in.
    public Task<List<ClubOutingDto>> GetByClubBetweenAsync(Guid clubId, Guid userId, DateTime from, DateTime to)
    {
        return _dbContext.ClubOutings
            .Where(outing => outing.ClubId == clubId && outing.DepartureAt >= from && outing.DepartureAt < to)
            .OrderBy(outing => outing.DepartureAt)
            .ThenBy(outing => outing.Id)
            .Select(outing => new ClubOutingDto(
                outing.Id,
                outing.TourId,
                string.Empty,
                outing.DepartureAt,
                outing.Status,
                outing.Registrations.Count,
                outing.Registrations.Any(registration => registration.UserId == userId)))
            .ToListAsync();
    }

    // The tour name, the registrants' e-mails and whether the viewer has the tour come from other modules,
    // so ClubOutingRegistrationQueries fills them in.
    public Task<ClubOutingDetailsDto?> GetByIdAsync(Guid outingId, Guid userId)
    {
        return _dbContext.ClubOutings
            .Where(outing => outing.Id == outingId)
            .Select(outing => new ClubOutingDetailsDto(
                outing.Id,
                outing.ClubId,
                outing.TourId,
                string.Empty,
                outing.DepartureAt,
                outing.Status,
                outing.Registrations.Count,
                outing.Registrations.Any(registration => registration.UserId == userId),
                false,
                outing.Registrations
                    .OrderBy(registration => registration.RegisteredAt)
                    .Select(registration => new OutingRegistrantDto(registration.UserId, null, registration.RegisteredAt))
                    .ToList()))
            .FirstOrDefaultAsync();
    }
}
