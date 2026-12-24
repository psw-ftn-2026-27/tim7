using Games.Application.GoalManagement;
using Games.Application.Goals;
using Games.Application.LocationChallenges;
using Games.Application.Quizzes;
using Games.Application.XpAccounts;
using Games.Domain.Goals;
using Games.Domain.LocationChallenges;
using Games.Domain.Quizzes;
using Games.Domain.Xp;
using Shared.Domain.Exceptions;

namespace Games.Application.QuizSolving;

public sealed class QuizSolvingService
{
    private readonly IQuizRepository _quizRepository;
    private readonly IQuizAttemptRepository _attemptRepository;
    private readonly IXpAccountRepository _xpAccountRepository;
    private readonly IGoalRepository _goalRepository;
    private readonly IGoalExpiryScheduler _expiryScheduler;
    private readonly IUnitOfWork _unitOfWork;

    public QuizSolvingService(
        IQuizRepository quizRepository,
        IQuizAttemptRepository attemptRepository,
        IXpAccountRepository xpAccountRepository,
        IGoalRepository goalRepository,
        IGoalExpiryScheduler expiryScheduler,
        IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _attemptRepository = attemptRepository;
        _xpAccountRepository = xpAccountRepository;
        _goalRepository = goalRepository;
        _expiryScheduler = expiryScheduler;
        _unitOfWork = unitOfWork;
    }

    public async Task ActivateQuizAsync(Guid userId, Guid quizId, LocationDto position)
    {
        var quiz = await GetQuizAsync(quizId);
        quiz.EnsureCanBeActivatedFrom(new Location(position.Latitude, position.Longitude));

        var attempt = await _attemptRepository.GetAsync(userId, quizId);
        if (attempt is null)
        {
            _attemptRepository.Add(new QuizAttempt(userId, quizId));
        }
        else
        {
            attempt.EnsureCanActivate();
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AnswerQuestionAsync(Guid userId, Guid quizId, AnswerDto dto)
    {
        var quiz = await GetQuizAsync(quizId);
        var attempt = await _attemptRepository.GetAsync(userId, quizId);
        if (attempt is null)
        {
            throw new NotFoundException($"The quiz {quizId} is not started.");
        }

        var isCorrect = quiz.CheckAnswer(dto.QuestionId, dto.AnswerOptionId);
        // CheckAnswer has just ensured the quiz is published, and a published quiz always has XP.
        attempt.Answer(
            new GivenAnswer(dto.QuestionId, dto.AnswerOptionId, isCorrect),
            quiz.Questions.Select(question => question.Id).ToList(),
            quiz.Xp!.Value);

        if (attempt.CompletedAt is not null)
        {
            await EarnXpAsync(userId, XpSource.Quiz, attempt.EarnedXp!.Value, attempt.CompletedAt.Value);
            await RecordGoalActivitiesAsync(userId, attempt.EarnedXp!.Value, ChallengeKind.Quiz, attempt.CompletedAt.Value);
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

    private async Task<Quiz> GetQuizAsync(Guid quizId)
    {
        var quiz = await _quizRepository.GetByIdAsync(quizId);
        if (quiz is null)
        {
            throw new NotFoundException($"Quiz {quizId} does not exist.");
        }
        return quiz;
    }
}
