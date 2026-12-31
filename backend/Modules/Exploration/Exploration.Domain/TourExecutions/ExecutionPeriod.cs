using Exploration.Domain.Tours;
using Shared.Domain;

namespace Exploration.Domain.TourExecutions;

// An uninterrupted stretch of time in which a session was active, with the path walked in it.
// An inner entity of the TourExecution aggregate: opened, extended and closed only by its session.
public sealed class ExecutionPeriod : Entity
{
    private readonly List<PathPoint> _path = [];

    public DateTime StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public IReadOnlyList<PathPoint> Path => _path.OrderBy(point => point.RecordedAt).ToList();

    private ExecutionPeriod() { }

    internal ExecutionPeriod(DateTime startedAt) : base(Guid.NewGuid())
    {
        StartedAt = startedAt;
    }

    internal void AddToPath(Location position, DateTime recordedAt)
    {
        _path.Add(new PathPoint(position, recordedAt));
    }

    internal void Close(DateTime endedAt)
    {
        EndedAt = endedAt;
    }

    internal TimeSpan DurationUntil(DateTime now) => (EndedAt ?? now) - StartedAt;

    // The sum of the distances between consecutive points of this period only.
    internal double DistanceInKilometers()
    {
        var path = Path;
        var kilometers = 0.0;
        for (var i = 1; i < path.Count; i++)
        {
            kilometers += path[i - 1].Location.DistanceTo(path[i].Location);
        }
        return kilometers;
    }
}
