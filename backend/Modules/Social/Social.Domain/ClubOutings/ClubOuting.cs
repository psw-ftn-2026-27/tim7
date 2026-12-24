using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.ClubOutings;

public sealed class ClubOuting : AggregateRoot
{
    public Guid ClubId { get; private set; }
    public Guid TourId { get; private set; }
    public DateTime DepartureAt { get; private set; }
    public ClubOutingStatus Status { get; private set; }
    private readonly List<OutingRegistration> _registrations = [];
    public IReadOnlyList<OutingRegistration> Registrations => _registrations;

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

    // Reachable only through ClubOutingOrganizer, which checks membership and the tour (P1, P8).
    internal void Register(Guid userId, DateTime now)
    {
        EnsureOpenForRegistration(now);
        if (IsRegistered(userId))
        {
            throw new DomainException("The user is already registered for the outing.");
        }

        _registrations.Add(new OutingRegistration(userId, now));
    }

    public void Unregister(Guid userId, DateTime now)
    {
        EnsureOpenForRegistration(now);
        var registration = _registrations.FirstOrDefault(registration => registration.UserId == userId);
        if (registration is null)
        {
            throw new DomainException("Only a registered user can unregister from the outing.");
        }

        _registrations.Remove(registration);
    }

    // Reachable only through ClubOutingOrganizer, which decides which outings a removed member leaves (P7).
    internal void DropRegistration(Guid userId)
    {
        _registrations.RemoveAll(registration => registration.UserId == userId);
    }

    private bool IsRegistered(Guid userId)
    {
        return _registrations.Any(registration => registration.UserId == userId);
    }

    private void EnsureOpenForRegistration(DateTime now)
    {
        if (Status == ClubOutingStatus.Cancelled)
        {
            throw new DomainException("Registration for a cancelled outing cannot change.");
        }
        if (DepartureAt <= now)
        {
            throw new DomainException("Registration for an outing can change only before its departure.");
        }
    }
}
