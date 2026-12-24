using Microsoft.EntityFrameworkCore;
using Payment.Application.TopUpRequesting;
using Payment.Application.TopUpRequests;
using Payment.Application.TopUpReviewing;
using Payment.Domain.TopUpRequests;
using Payment.Domain.Wallets;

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
                request.Status,
                request.Decision == null ? null : request.Decision.RejectionReason,
                request.Decision != null && _dbContext.Set<Transaction>().Any(transaction =>
                    transaction.Id == request.Decision.DepositId && transaction.IsReversed)))
            .ToListAsync();
    }

    public Task<List<PendingTopUpRequestDto>> GetPendingAsync()
    {
        return _dbContext.TopUpRequests
            .Where(request => request.Status == TopUpRequestStatus.Pending)
            .OrderBy(request => request.CreatedAt)
            .Select(request => new PendingTopUpRequestDto(
                request.Id,
                request.UserId,
                null,
                request.Amount,
                request.RequestedTour == null ? null : request.RequestedTour.Name,
                request.CreatedAt))
            .ToListAsync();
    }
}
