using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.Postcards;

// A postcard a tourist made from a key point. It keeps copies of the key point's data,
// so a later change of the tour does not change a postcard that was already sent.
public sealed class Postcard : AggregateRoot
{
    private const int MaximumMessageLength = 200;

    public Guid TouristId { get; private set; }
    public Guid TourId { get; private set; }
    public Guid KeyPointId { get; private set; }
    public string KeyPointName { get; private set; }
    public Location Location { get; private set; }
    public string Image { get; private set; }
    public Excerpt Excerpt { get; private set; }
    public string? Message { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? OpenedAt { get; private set; }

    private Postcard()
    {
        KeyPointName = null!;
        Location = null!;
        Image = null!;
        Excerpt = null!;
    }

    public Postcard(Guid touristId, Guid tourId, Guid keyPointId, string keyPointName, Location location, string image, Excerpt excerpt, string? message)
        : base(Guid.NewGuid())
    {
        if (message?.Length > MaximumMessageLength)
        {
            throw new DomainException($"A postcard's message cannot be longer than {MaximumMessageLength} characters.");
        }

        TouristId = touristId;
        TourId = tourId;
        KeyPointId = keyPointId;
        KeyPointName = keyPointName;
        // A copy, not the key point's instance: EF stores each owned Location as its own value and rejects one instance in two places.
        Location = new Location(location.Latitude, location.Longitude);
        Image = image;
        Excerpt = excerpt;
        Message = message;
        CreatedAt = DateTime.UtcNow;
    }

    // Only the first opening counts, and never one by the tourist who made the postcard. The viewer is null when not signed in.
    public void Open(Guid? viewerId, DateTime now)
    {
        if (OpenedAt is not null || viewerId == TouristId)
        {
            return;
        }

        OpenedAt = now;
    }
}
