using Exploration.Domain.Tours;

namespace Exploration.Domain.TourExecutions;

// Where the tourist was at one position check.
public sealed record PathPoint
{
    public Location Location { get; private init; }
    public DateTime RecordedAt { get; private init; }

    private PathPoint()
    {
        Location = null!;
    }

    public PathPoint(Location location, DateTime recordedAt)
    {
        // A copy, not the same instance: EF stores each owned Location as its own value and rejects one instance in two places.
        Location = new Location(location.Latitude, location.Longitude);
        RecordedAt = recordedAt;
    }
}
