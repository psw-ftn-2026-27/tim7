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
}
