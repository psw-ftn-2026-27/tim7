using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.Postcards;

// Making a postcard looks at the tour's key point and the tourist's sessions of the tour,
// so the rules live here and not in one Postcard.
public sealed class PostcardMaker
{
    // A completed key point counts whatever the session's status, so also when the session was abandoned later.
    public void EnsureCanMake(Guid touristId, Tour tour, IReadOnlyList<TourExecution> executions, KeyPoint keyPoint)
    {
        var hasCompleted = executions.Any(execution =>
            execution.TouristId == touristId
            && execution.TourId == tour.Id
            && execution.HasCompleted(keyPoint.Id));
        if (!hasCompleted)
        {
            throw new DomainException("A postcard can be made only from a key point the tourist has completed.");
        }
    }

    // Without a selection the postcard carries the beginning of the story, and without a photo the key point's image.
    public Postcard Make(Guid touristId, Tour tour, IReadOnlyList<TourExecution> executions, KeyPoint keyPoint, string? selection, string? photo, string? message)
    {
        EnsureCanMake(touristId, tour, executions, keyPoint);

        var excerpt = selection is null
            ? Excerpt.BeginningOf(keyPoint.Description)
            : new Excerpt(keyPoint.Description, selection);
        return new Postcard(touristId, tour.Id, keyPoint.Id, keyPoint.Name, keyPoint.Location, photo ?? keyPoint.Image, excerpt, message);
    }
}
