using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.ClubOutings;

public sealed class ClubOuting : AggregateRoot
{
    public Guid ClubId { get; private set; }
    public Guid TourId { get; private set; }
    public DateTime DepartureAt { get; private set; }
    public ClubOutingStatus Status { get; private set; }

    private ClubOuting() { }

    // Reachable only through Club.ScheduleOuting, which decides who may schedule (P1, P2, P4).
    internal ClubOuting(Guid clubId, Guid tourId, DateTime departureAt, DateTime now)
        : base(Guid.NewGuid())
    {
        if (departureAt <= now)
        {
            throw new DomainException("The departure of an outing must be in the future.");
        }

        ClubId = clubId;
        TourId = tourId;
        DepartureAt = departureAt;
        Status = ClubOutingStatus.Scheduled;
    }

    // Reachable only through ClubOutingOrganizer, which checks that the user is an organizer (P5).
    internal void Cancel(DateTime now)
    {
        if (Status == ClubOutingStatus.Cancelled)
        {
            throw new DomainException("The outing is already cancelled.");
        }
        if (DepartureAt <= now)
        {
            throw new DomainException("An outing can be cancelled only before its departure.");
        }

        Status = ClubOutingStatus.Cancelled;
    }

    // A closed club leaves its past and already cancelled outings as they are (P9).
    internal void CancelBecauseClubClosed(DateTime now)
    {
        if (Status == ClubOutingStatus.Cancelled || DepartureAt <= now)
        {
            return;
        }

        Status = ClubOutingStatus.Cancelled;
    }
}
