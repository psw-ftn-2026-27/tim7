using Payment.Application.TopUpRequests;
using Payment.Application.Wallets;
using Payment.Domain.Approval;
using Payment.Domain.TopUpRequests;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.TopUpReviewing;

public sealed class TopUpReviewingService
{
    private readonly ITopUpRequestRepository _requestRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TopUpApproval _topUpApproval;

    public TopUpReviewingService(
        ITopUpRequestRepository requestRepository,
        IWalletRepository walletRepository,
        IUnitOfWork unitOfWork,
        TopUpApproval topUpApproval)
    {
        _requestRepository = requestRepository;
        _walletRepository = walletRepository;
        _unitOfWork = unitOfWork;
        _topUpApproval = topUpApproval;
    }

    public async Task ApproveRequestAsync(Guid administratorId, Guid requestId)
    {
        var request = await GetRequestAsync(requestId);

        // A wallet that does not exist yet is created, as when an administrator deposits to a user without one.
        var wallet = await _walletRepository.GetByUserIdAsync(request.UserId);
        if (wallet is null)
        {
            wallet = new Wallet(request.UserId);
            _walletRepository.Add(wallet);
        }

        _topUpApproval.Approve(request, wallet, administratorId, DateTime.UtcNow);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RejectRequestAsync(Guid administratorId, Guid requestId, string reason)
    {
        var request = await GetRequestAsync(requestId);

        request.Reject(administratorId, reason, DateTime.UtcNow);

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<TopUpRequest> GetRequestAsync(Guid requestId)
    {
        var request = await _requestRepository.GetByIdAsync(requestId);
        if (request is null)
        {
            throw new NotFoundException("The top-up request does not exist.");
        }

        return request;
    }
}
