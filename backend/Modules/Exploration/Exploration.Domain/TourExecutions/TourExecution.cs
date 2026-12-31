using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourExecutions;

// A tourist's session of walking a tour. It refers to the tourist and the tour by ID only.
public sealed class TourExecution : AggregateRoot
{
    // How long after its last activity an abandoned session can still be resumed.
    public static readonly TimeSpan ResumeWindow = TimeSpan.FromDays(7);

    private readonly List<KeyPointCompletion> _keyPointCompletions = [];
    private readonly List<ExecutionPeriod> _periods = [];

    public Guid TouristId { get; private set; }
    public Guid TourId { get; private set; }

    // The postcard the session was started from, if any.
    public Guid? PostcardId { get; private set; }
    public TourExecutionStatus Status { get; private set; }
    public Location StartLocation { get; private set; }
    public Location LastKnownLocation { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime LastActivityAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public double CompletionPercentage { get; private set; }
    public IReadOnlyList<KeyPointCompletion> KeyPointCompletions => _keyPointCompletions;

    // The active periods of the session. A session from before paths were recorded has none.
    public IReadOnlyList<ExecutionPeriod> Periods => _periods.OrderBy(period => period.StartedAt).ToList();

    private ExecutionPeriod? OpenPeriod => _periods.SingleOrDefault(period => period.EndedAt is null);

    private TourExecution()
    {
        StartLocation = null!;
        LastKnownLocation = null!;
    }

    public TourExecution(Guid touristId, Guid tourId, Location startLocation, Guid? postcardId = null)
        : base(Guid.NewGuid())
    {
        TouristId = touristId;
        TourId = tourId;
        PostcardId = postcardId;
        StartLocation = startLocation;
        // A copy, not the same instance: EF stores each owned Location as its own value and rejects one instance in two places.
        LastKnownLocation = new Location(startLocation.Latitude, startLocation.Longitude);
        Status = TourExecutionStatus.Active;
        StartedAt = DateTime.UtcNow;
        LastActivityAt = StartedAt;

        var firstPeriod = new ExecutionPeriod(StartedAt);
        firstPeriod.AddToPath(startLocation, StartedAt);
        _periods.Add(firstPeriod);
    }

    public bool HasCompleted(Guid keyPointId)
    {
        return _keyPointCompletions.Any(completion => completion.KeyPointId == keyPointId);
    }

    // Until a session is abandoned, a key point it has not completed is still ahead of the tourist and not missed.
    public bool HasMissed(Guid keyPointId)
    {
        return Status == TourExecutionStatus.Abandoned && !HasCompleted(keyPointId);
    }

    // Counts only the active periods; an open one lasts until the given time.
    public TimeSpan DurationUntil(DateTime now)
    {
        if (_periods.Count == 0)
        {
            return (EndedAt ?? now) - StartedAt;
        }

        return _periods.Aggregate(TimeSpan.Zero, (total, period) => total + period.DurationUntil(now));
    }

    public double DistanceInKilometers()
    {
        return _periods.Sum(period => period.DistanceInKilometers());
    }

    public void RecordPosition(Location position)
    {
        EnsureIsActive("Only an active tour can record a position.");

        LastKnownLocation = position;
        LastActivityAt = DateTime.UtcNow;

        var period = OpenPeriod;
        if (period is null)
        {
            // Only an active session from before paths were recorded has no open period; its period covers it from the start.
            period = new ExecutionPeriod(StartedAt);
            _periods.Add(period);
        }
        period.AddToPath(position, LastActivityAt);
    }

    // Completing the last of the tour's key points completes the session.
    public void CompleteKeyPoint(Guid keyPointId, int keyPointCount)
    {
        EnsureIsActive("Only an active tour can complete a key point.");
        if (HasCompleted(keyPointId))
        {
            throw new DomainException("The key point is already completed.");
        }

        _keyPointCompletions.Add(new KeyPointCompletion(keyPointId, DateTime.UtcNow));
        CompletionPercentage = _keyPointCompletions.Count * 100.0 / keyPointCount;
        if (_keyPointCompletions.Count >= keyPointCount)
        {
            End(TourExecutionStatus.Completed);
        }
    }

    public void Abandon()
    {
        EnsureIsActive("Only an active tour can be abandoned.");

        End(TourExecutionStatus.Abandoned);
    }

    // The session goes on with everything it has recorded; the new period gets its first position from the next position check.
    public void Resume(DateTime now)
    {
        if (Status != TourExecutionStatus.Abandoned)
        {
            throw new DomainException("Only an abandoned tour can be resumed.");
        }
        if (now - LastActivityAt > ResumeWindow)
        {
            throw new DomainException($"A tour can be resumed only within {ResumeWindow.Days} days of its last activity.");
        }

        if (_periods.Count == 0)
        {
            // A session from before paths were recorded; without this period its duration before the pause would be lost.
            var periodBeforePause = new ExecutionPeriod(StartedAt);
            periodBeforePause.Close(EndedAt!.Value);
            _periods.Add(periodBeforePause);
        }

        Status = TourExecutionStatus.Active;
        EndedAt = null;
        LastActivityAt = now;
        _periods.Add(new ExecutionPeriod(now));
    }

    private void End(TourExecutionStatus status)
    {
        var endedAt = DateTime.UtcNow;

        Status = status;
        EndedAt = endedAt;
        OpenPeriod?.Close(endedAt);
    }

    private void EnsureIsActive(string message)
    {
        if (Status != TourExecutionStatus.Active)
        {
            throw new DomainException(message);
        }
    }
}
