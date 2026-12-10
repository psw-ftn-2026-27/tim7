using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.Narrations;

// The narration rules look at both the tour and its narration, so they live here and not in one of the two aggregates.
public sealed class TourNarrator
{
    public const int MaximumDescriptionLength = 3000;

    // P1 and P9: only the author changes the narration, and only while the tour is a draft or archived.
    public void EnsureCanChange(Tour tour, Guid authorId)
    {
        EnsureIsAuthor(tour, authorId);
        if (tour.Status != TourStatus.Draft && tour.Status != TourStatus.Archived)
        {
            throw new DomainException("A narration can be changed only while the tour is a draft or archived.");
        }
    }

    // P1 and P9, and a tour has at most one narration.
    public TourNarration Enable(Tour tour, Guid authorId, TourNarration? existingNarration, VoiceSettings voiceSettings)
    {
        EnsureCanChange(tour, authorId);
        if (existingNarration is not null)
        {
            throw new DomainException("The tour already has a narration.");
        }

        return TourNarration.Enable(tour.Id, voiceSettings);
    }

    // P9: another author's tour gives the same answer as a missing tour, as the ownership check of the tour commands does.
    public void EnsureIsAuthor(Tour tour, Guid authorId)
    {
        if (tour.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour {tour.Id} does not exist.");
        }
    }

    // P10: such a key point is never sent to the speech service.
    public bool IsDescriptionTooLong(KeyPoint keyPoint)
    {
        return keyPoint.Description.Length > MaximumDescriptionLength;
    }

    // P5 and P10: the key points, in order, without a current recording and with a description short enough to narrate.
    public List<KeyPoint> PointsToGenerate(Tour tour, TourNarration narration)
    {
        return tour.KeyPoints
            .Where(keyPoint => narration.StateOf(keyPoint.Id, keyPoint.Description) != RecordingState.Current)
            .Where(keyPoint => !IsDescriptionTooLong(keyPoint))
            .ToList();
    }

    // P7: called before Tour.Publish and Tour.Reactivate. A tour without a narration has nothing to check.
    public void EnsureReadyForPublishing(Tour tour, TourNarration? narration)
    {
        if (narration is null)
        {
            return;
        }
        if (tour.KeyPoints.Any(keyPoint => narration.StateOf(keyPoint.Id, keyPoint.Description) != RecordingState.Current))
        {
            throw new DomainException("A tour with narration can be published only when every key point has a current recording.");
        }
    }
}
