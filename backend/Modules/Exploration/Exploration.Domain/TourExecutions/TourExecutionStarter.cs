using Exploration.Domain.Postcards;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

// Starting or resuming a tour looks at the tourist's other sessions, so the rules live here and not in one TourExecution.
public sealed class TourExecutionStarter
{
    // Returns the active session when it is already this tour, and a new session otherwise.
    // A postcard never prevents the start: the new session remembers it only when it is of this tour and another tourist made it.
    public TourExecution Start(Guid touristId, Tour tour, Location startLocation, bool hasPurchased, TourExecution? activeExecution, Postcard? postcard)
    {
        if (tour.Price?.IsFree != true && !hasPurchased)
        {
            throw new DomainException("A tour can be started only when it is free or purchased.");
        }
        if (activeExecution is not null && activeExecution.TourId == tour.Id)
        {
            return activeExecution;
        }
        if (activeExecution is not null)
        {
            throw new DomainException("Another tour is already active. Continue or abandon it before starting a new one.");
        }

        Guid? postcardId = postcard is not null && postcard.TourId == tour.Id && postcard.TouristId != touristId ? postcard.Id : null;
        return new TourExecution(touristId, tour.Id, startLocation, postcardId);
    }

    // The latest session is the one of the same tour that was started last, whatever its status.
    public void Resume(TourExecution execution, Tour tour, bool hasPurchased, TourExecution latestExecution, TourExecution? activeExecution, DateTime now)
    {
        if (latestExecution.Id != execution.Id)
        {
            throw new DomainException("Only the most recently started session of a tour can be resumed.");
        }
        if (activeExecution is not null && activeExecution.Id != execution.Id)
        {
            throw new DomainException("Another tour is already active. Complete or abandon it before resuming this one.");
        }
        if (tour.Price?.IsFree != true && !hasPurchased)
        {
            throw new DomainException("This tour is no longer available to you because your purchase has ended.");
        }

        execution.Resume(now);
    }
}
