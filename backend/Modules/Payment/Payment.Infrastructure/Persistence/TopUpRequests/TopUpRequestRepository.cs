using Microsoft.EntityFrameworkCore;
using Payment.Application.TopUpRequests;
using Payment.Domain.TopUpRequests;

namespace Payment.Infrastructure.Persistence.TopUpRequests;

internal sealed class TopUpRequestRepository : ITopUpRequestRepository
{
    private readonly PaymentDbContext _dbContext;

    public TopUpRequestRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TopUpRequest?> GetByIdAsync(Guid id)
    {
        return _dbContext.TopUpRequests.FirstOrDefaultAsync(request => request.Id == id);
    }

    public void Add(TopUpRequest request)
    {
        _dbContext.TopUpRequests.Add(request);
    }
}
