using Games.Application.Goals;
using Games.Domain.Goals;
using Shared.Domain.Exceptions;

namespace Games.Application.GoalManagement;

public sealed class GoalManagementService
{
    private readonly IGoalRepository _goalRepository;
    private readonly IGoalExpiryScheduler _expiryScheduler;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ActiveGoalLimit _activeGoalLimit = new();

    public GoalManagementService(IGoalRepository goalRepository, IGoalExpiryScheduler expiryScheduler, IUnitOfWork unitOfWork)
    {
        _goalRepository = goalRepository;
        _expiryScheduler = expiryScheduler;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(Guid userId, CreateGoalDto dto)
    {
        var activeGoals = await _goalRepository.GetActiveByUserAsync(userId);
        _activeGoalLimit.EnsureCanAddGoal(activeGoals);

        var goal = new Goal(userId, new GoalType(dto.Kind, dto.ChallengeKind), dto.TargetValue, dto.Deadline, DateTime.UtcNow);
        _goalRepository.Add(goal);

        await _expiryScheduler.ScheduleExpiryAsync(goal.Id, goal.Deadline);
        await _unitOfWork.SaveChangesAsync();

        return goal.Id;
    }

    public async Task UpdateAsync(Guid userId, Guid id, UpdateGoalDto dto)
    {
        var goal = await GetGoalAsync(id);

        goal.ChangeTargetAndDeadline(userId, dto.TargetValue, dto.Deadline, DateTime.UtcNow);

        // A goal the change has just fulfilled no longer expires.
        if (goal.Status == GoalStatus.Fulfilled)
        {
            await _expiryScheduler.CancelExpiryAsync(goal.Id);
        }
        else
        {
            await _expiryScheduler.ScheduleExpiryAsync(goal.Id, goal.Deadline);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid userId, Guid id)
    {
        var goal = await GetGoalAsync(id);

        goal.EnsureCanBeDeleted(userId);
        _goalRepository.Remove(goal);

        await _expiryScheduler.CancelExpiryAsync(goal.Id);
        await _unitOfWork.SaveChangesAsync();
    }

    // Called only by the expiry job. A goal deleted in the meantime needs nothing.
    public async Task ExpireAsync(Guid id)
    {
        var goal = await _goalRepository.GetByIdAsync(id);
        if (goal is null)
        {
            return;
        }

        goal.Expire(DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Goal> GetGoalAsync(Guid id)
    {
        var goal = await _goalRepository.GetByIdAsync(id);
        if (goal is null)
        {
            throw new NotFoundException($"Goal {id} does not exist.");
        }
        return goal;
    }
}
