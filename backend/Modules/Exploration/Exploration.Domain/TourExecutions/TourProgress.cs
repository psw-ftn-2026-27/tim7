using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

// Checking a position compares the tour's key points with the session's completions, so the rule lives here and not in one TourExecution.
public sealed class TourProgress
{
    private const double ReachDistanceInKilometers = 0.05;

    // Records the position and completes at most one key point: the first by order the session has not completed, when it is near.
    // A purchase can end during the tour; the session then stays active, but nothing is recorded in it.
    public void CheckPosition(TourExecution execution, Tour tour, bool hasPurchased, Location position)
    {
        if (tour.Price?.IsFree != true && !hasPurchased)
        {
            throw new DomainException("This tour is no longer available to you, so new key points do not count.");
        }

        execution.RecordPosition(position);

        var keyPoints = tour.KeyPoints;
        var nextKeyPoint = keyPoints.FirstOrDefault(keyPoint => !execution.HasCompleted(keyPoint.Id));
        if (nextKeyPoint is not null && nextKeyPoint.Location.DistanceTo(position) <= ReachDistanceInKilometers)
        {
            execution.CompleteKeyPoint(nextKeyPoint.Id, keyPoints.Count);
        }
    }
}
