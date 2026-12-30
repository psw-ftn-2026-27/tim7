using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.Reviews;

// Reviewing looks at the tour, all of the tourist's sessions of it and their existing review,
// so the rules live here and not in one Review.
public sealed class TourReviewer
{
    private const double MinimumCompletionPercentage = 35;
    private static readonly TimeSpan MaximumInactivity = TimeSpan.FromDays(7);

    public Review Write(Guid touristId, Tour tour, bool hasPurchased, IReadOnlyList<TourExecution> executions, Review? existingReview, Rating rating, string comment, List<string> images, DateTime now)
    {
        EnsureConditionsAreMet(tour, hasPurchased, executions, now);
        if (existingReview is not null)
        {
            throw new DomainException("The tourist has already reviewed this tour.");
        }

        var completionPercentage = executions.Max(execution => execution.CompletionPercentage);
        return new Review(touristId, tour.Id, rating, comment, images, completionPercentage);
    }

    public void Edit(Review review, Tour tour, bool hasPurchased, IReadOnlyList<TourExecution> executions, Rating rating, string comment, List<string>? images, DateTime now)
    {
        EnsureConditionsAreMet(tour, hasPurchased, executions, now);

        review.Edit(rating, comment, images);
    }

    // A tour can be started only when it is free or purchased, so a session proves the purchase even after it has ended.
    // The conditions are checked in order: purchase, progress in any session, then recent activity on the latest session.
    // The caller passes the current time, so the 7-day rule does not read the clock itself.
    public UnmetReviewCondition? FindUnmetCondition(Tour tour, bool hasPurchased, IReadOnlyList<TourExecution> executions, DateTime now)
    {
        if (tour.Price?.IsFree != true && !hasPurchased && executions.Count == 0)
        {
            return UnmetReviewCondition.TourNotPurchased;
        }
        if (!executions.Any(execution => execution.CompletionPercentage > MinimumCompletionPercentage))
        {
            return UnmetReviewCondition.NotEnoughKeyPointsCompleted;
        }

        var latestExecution = executions.MaxBy(execution => execution.StartedAt)!;
        if (now - latestExecution.LastActivityAt > MaximumInactivity)
        {
            return UnmetReviewCondition.LastActivityTooLongAgo;
        }

        return null;
    }

    private void EnsureConditionsAreMet(Tour tour, bool hasPurchased, IReadOnlyList<TourExecution> executions, DateTime now)
    {
        var unmetCondition = FindUnmetCondition(tour, hasPurchased, executions, now);
        if (unmetCondition == UnmetReviewCondition.TourNotPurchased)
        {
            throw new DomainException("A tour can be reviewed only when it is free or purchased.");
        }
        if (unmetCondition == UnmetReviewCondition.NotEnoughKeyPointsCompleted)
        {
            throw new DomainException($"A tour can be reviewed only after completing more than {MinimumCompletionPercentage}% of its key points in one session.");
        }
        if (unmetCondition == UnmetReviewCondition.LastActivityTooLongAgo)
        {
            throw new DomainException($"A tour can be reviewed only within {MaximumInactivity.Days} days of the last activity on its latest session.");
        }
    }
}
