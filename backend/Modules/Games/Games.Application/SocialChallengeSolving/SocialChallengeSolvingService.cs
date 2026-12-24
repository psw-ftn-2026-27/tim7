using Games.Application.GoalManagement;
using Games.Application.Goals;
using Games.Application.LocationChallenges;
using Games.Application.SocialChallenges;
using Games.Application.XpAccounts;
using Games.Domain.Goals;
using Games.Domain.LocationChallenges;
using Games.Domain.SocialChallenges;
using Games.Domain.Xp;
using Shared.Domain.Exceptions;

namespace Games.Application.SocialChallengeSolving;

public sealed class SocialChallengeSolvingService
{
    private readonly ISocialChallengeRepository _challengeRepository;
    private readonly ISocialChallengeRunRepository _runRepository;
    private readonly IXpAccountRepository _xpAccountRepository;
    private readonly IGoalRepository _goalRepository;
    private readonly IGoalExpiryScheduler _expiryScheduler;
    private readonly IUnitOfWork _unitOfWork;

    public SocialChallengeSolvingService(
        ISocialChallengeRepository challengeRepository,
        ISocialChallengeRunRepository runRepository,
        IXpAccountRepository xpAccountRepository,
        IGoalRepository goalRepository,
        IGoalExpiryScheduler expiryScheduler,
        IUnitOfWork unitOfWork)
    {
        _challengeRepository = challengeRepository;
        _runRepository = runRepository;
        _xpAccountRepository = xpAccountRepository;
        _goalRepository = goalRepository;
        _expiryScheduler = expiryScheduler;
        _unitOfWork = unitOfWork;
    }

    public async Task ActivateAsync(Guid userId, Guid challengeId, LocationDto position)
    {
        var challenge = await GetChallengeAsync(challengeId);
        // The active window is a time of day as the administrator entered it, so it is compared with the server's local time.
        challenge.EnsureCanBeActivatedFrom(ToLocation(position), TimeOnly.FromDateTime(DateTime.Now));

        var hasSolvedBefore = await _runRepository.GetSolvedByAsync(challengeId, userId) is not null;
        var run = await _runRepository.GetActiveAsync(challengeId);
        if (run is null)
        {
            run = new SocialChallengeRun(challengeId, userId);
            _runRepository.Add(run);
        }
        // Called for a new run too, so that the run alone decides whether a user who solved the challenge may join.
        run.Join(userId, hasSolvedBefore);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ReportPositionAsync(Guid userId, Guid challengeId, LocationDto position)
    {
        var challenge = await GetChallengeAsync(challengeId);
        var run = await _runRepository.GetActiveWithParticipantAsync(challengeId, userId);
        if (run is null)
        {
            throw new NotFoundException($"You have not joined an active run of the challenge {challengeId}.");
        }

        run.ReportPosition(
            userId,
            challenge.IsInRange(ToLocation(position)),
            DateTime.UtcNow,
            challenge.Gathering.People,
            challenge.Xp);

        // Every participant who solved the challenge gets the XP.
        foreach (var participant in run.Participants.Where(item => item.SolvedAt is not null))
        {
            await EarnXpAsync(participant.UserId, XpSource.SocialChallenge, participant.EarnedXp!.Value, participant.SolvedAt!.Value);
            await RecordGoalActivitiesAsync(participant.UserId, participant.EarnedXp!.Value, ChallengeKind.Social, participant.SolvedAt!.Value);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    // Every active goal of the user counts what the user has just done; a fulfilled goal no longer expires.
    private async Task RecordGoalActivitiesAsync(Guid userId, int xp, ChallengeKind challengeKind, DateTime at)
    {
        var goals = await _goalRepository.GetActiveByUserAsync(userId);
        foreach (var goal in goals)
        {
            goal.RecordActivity(GoalActivity.XpEarned(xp, at));
            goal.RecordActivity(GoalActivity.ChallengeSolved(challengeKind, at));
            if (goal.Status == GoalStatus.Fulfilled)
            {
                await _expiryScheduler.CancelExpiryAsync(goal.Id);
            }
        }
    }

    private async Task EarnXpAsync(Guid userId, XpSource source, int amount, DateTime now)
    {
        var account = await _xpAccountRepository.GetByUserAsync(userId);
        if (account is null)
        {
            account = new XpAccount(userId);
            _xpAccountRepository.Add(account);
        }

        account.EarnXp(source, amount, now);
    }

    private async Task<SocialChallenge> GetChallengeAsync(Guid challengeId)
    {
        var challenge = await _challengeRepository.GetByIdAsync(challengeId);
        if (challenge is null)
        {
            throw new NotFoundException($"Social challenge {challengeId} does not exist.");
        }
        return challenge;
    }

    private static Location ToLocation(LocationDto position)
    {
        return new Location(position.Latitude, position.Longitude);
    }
}
