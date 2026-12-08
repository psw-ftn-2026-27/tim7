using Microsoft.EntityFrameworkCore;
using Payment.Application.TopUpRequesting;
using Payment.Application.TopUpRequests;

namespace Payment.Infrastructure.Persistence.TopUpRequests;

internal sealed class TopUpRequestReadRepository : ITopUpRequestReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public TopUpRequestReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<TopUpRequestDto>> GetByUserAsync(Guid userId)
    {
        return _dbContext.TopUpRequests
            .Where(request => request.UserId == userId)
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new TopUpRequestDto(
                request.Id,
                request.Amount,
                request.RequestedTour == null ? null : request.RequestedTour.Name,
                request.CreatedAt,
                request.Status))
            .ToListAsync();
    }
}
