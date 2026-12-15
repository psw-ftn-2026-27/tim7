using Shared.Domain.Exceptions;
using Social.Domain.Clubs;

namespace Social.Domain.ClubOutings;

// Rules that need both the club and its outings: who may cancel an outing and what closing a club does to them.
public static class ClubOutingOrganizer
{
    // Whoever is an organizer now may cancel, not only whoever scheduled the outing (P5, P8).
    public static void Cancel(Club club, ClubOuting outing, Guid userId, DateTime now)
    {
        if (!club.IsOrganizer(userId))
        {
            throw new DomainException("Only the owner or a moderator of the club can cancel its outing.");
        }

        outing.Cancel(now);
    }

    public static void CloseClub(Club club, List<ClubOuting> outings, Guid userId, DateTime now)
    {
        club.Close(userId);
        foreach (var outing in outings)
        {
            outing.CancelBecauseClubClosed(now);
        }
    }

    // Any member of the club may register: the owner, a moderator or a regular member (P1, P8).
    public static void Register(Club club, ClubOuting outing, Guid userId, bool isTourFree, bool hasPurchased, DateTime now)
    {
        if (!club.IsMember(userId))
        {
            throw new DomainException("Only a member of the club can register for its outing.");
        }
        if (!CanJoinTour(isTourFree, hasPurchased))
        {
            throw new DomainException("Only a user who has purchased the tour can register for its outing.");
        }

        outing.Register(userId, now);
    }

    // A removed member leaves the scheduled outings that have not departed; past and cancelled ones stay as they are (P7).
    public static void RemoveMember(Club club, List<ClubOuting> outings, Guid removerId, Guid userId, DateTime now)
    {
        club.RemoveMember(removerId, userId);
        foreach (var outing in outings)
        {
            if (outing.Status == ClubOutingStatus.Scheduled && outing.DepartureAt > now)
            {
                outing.DropRegistration(userId);
            }
        }
    }

    // A user may go on the tour when it is free or when they have purchased it (P8).
    public static bool CanJoinTour(bool isTourFree, bool hasPurchased)
    {
        return isTourFree || hasPurchased;
    }
}
