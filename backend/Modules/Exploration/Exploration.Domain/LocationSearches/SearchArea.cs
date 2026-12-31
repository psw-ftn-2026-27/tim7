using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

// The rectangle an author picks on the map, given by its south-west and north-east corners.
public sealed record SearchArea
{
    public Location SouthWest { get; private init; }
    public Location NorthEast { get; private init; }

    private SearchArea()
    {
        SouthWest = null!;
        NorthEast = null!;
    }

    public SearchArea(Location southWest, Location northEast)
    {
        if (northEast.Latitude < southWest.Latitude || northEast.Longitude < southWest.Longitude)
        {
            throw new DomainException("The area must have its south-west corner below and left of its north-east corner.");
        }

        SouthWest = southWest;
        NorthEast = northEast;
    }
}
