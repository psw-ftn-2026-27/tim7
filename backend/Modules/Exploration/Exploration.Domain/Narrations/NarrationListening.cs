using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.Narrations;

// Who may listen looks at the tour and the listener's active session, so the rule lives here and not in one aggregate.
public sealed class NarrationListening
{
    // P1: the tour's author, or a tourist with an active or completed session of this very tour.
    // A completed session still counts, so the recording of the last key point plays after the tour ends;
    // an abandoned session stays stored with the same TourId and does not count.
    public void EnsureCanListen(Tour tour, IReadOnlyList<TourExecution> touristExecutions, Guid userId)
    {
        if (tour.AuthorId == userId)
        {
            return;
        }
        if (touristExecutions.Any(execution =>
                execution.TouristId == userId
                && execution.TourId == tour.Id
                && execution.Status is TourExecutionStatus.Active or TourExecutionStatus.Completed))
        {
            return;
        }

        throw new DomainException("The tour's recordings can be heard only by its author or by a tourist who is taking or has completed the tour.");
    }
}
