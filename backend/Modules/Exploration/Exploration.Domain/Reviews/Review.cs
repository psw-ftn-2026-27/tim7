using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.Reviews;

// A tourist's review of a tour. It refers to the tourist and the tour by ID only.
public sealed class Review : AggregateRoot
{
    public Guid TouristId { get; private set; }
    public Guid TourId { get; private set; }
    public Rating Rating { get; private set; }
    public string Comment { get; private set; }
    public List<string> Images { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public double CompletionPercentage { get; private set; }

    private Review()
    {
        Rating = null!;
        Comment = null!;
        Images = null!;
    }

    public Review(Guid touristId, Guid tourId, Rating rating, string comment, List<string> images, double completionPercentage)
        : base(Guid.NewGuid())
    {
        EnsureCommentIsPresent(comment);

        TouristId = touristId;
        TourId = tourId;
        Rating = rating;
        Comment = comment;
        Images = images;
        CompletionPercentage = completionPercentage;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    // Missing images keep the review's current ones; new images replace all of them.
    public void Edit(Rating rating, string comment, List<string>? images)
    {
        EnsureCommentIsPresent(comment);

        Rating = rating;
        Comment = comment;
        Images = images ?? Images;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void EnsureCommentIsPresent(string comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new DomainException("A review requires a comment.");
        }
    }
}
