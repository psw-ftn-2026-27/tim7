using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.SafePurchases;

// The completed share is the part of the tour's key points the buyer has completed, from 0 to 1.
public sealed class SafePurchase : AggregateRoot
{
    public Guid BuyerId { get; private set; }
    public Guid TourId { get; private set; }
    public Guid AuthorId { get; private set; }
    public int FullPrice { get; private set; }
    public int MinimumPrice { get; private set; }
    public DateTime Deadline { get; private set; }
    // Empty while the purchase is ongoing.
    public SafePurchaseOutcome? Outcome { get; private set; }
    public DateTime? ConcludedAt { get; private set; }
    public int? FinalPrice { get; private set; }

    private SafePurchase() { }

    public SafePurchase(Guid buyerId, Guid tourId, Guid authorId, int fullPrice, DateTime now) : base(Guid.NewGuid())
    {
        if (fullPrice <= 0)
        {
            throw new DomainException("A safe purchase requires a price in whole EC greater than zero.");
        }

        BuyerId = buyerId;
        TourId = tourId;
        AuthorId = authorId;
        FullPrice = fullPrice;
        MinimumPrice = MinimumPriceFor(fullPrice);
        Deadline = now.AddDays(SafePurchaseOption.DeadlineInDays);
    }

    public static int MinimumPriceFor(int fullPrice)
    {
        return Math.Max(RoundToWholeEc(fullPrice * SafePurchaseOption.MinimumPricePercentage / 100m), 1);
    }

    public int PriceFor(decimal completedShare)
    {
        return MinimumPrice + RoundToWholeEc((FullPrice - MinimumPrice) * completedShare);
    }

    // Key points completed after the deadline do not count, even when the system concludes the purchase later.
    public DateTime ProgressCutoff(DateTime now)
    {
        return now < Deadline ? now : Deadline;
    }

    public void Abandon(decimal completedShare, DateTime now)
    {
        EnsureIsOngoing();
        if (IsDue(completedShare, now))
        {
            throw new DomainException("A safe purchase cannot be abandoned after its deadline or once the whole tour is completed.");
        }

        Finish(SafePurchaseOutcome.Abandoned, completedShare, now);
    }

    // The whole tour completed before the deadline counts as completed, even when the deadline has passed since.
    public void Conclude(decimal completedShare, DateTime now)
    {
        EnsureIsOngoing();
        if (!IsDue(completedShare, now))
        {
            throw new DomainException("A safe purchase is concluded only after its deadline or once the whole tour is completed.");
        }

        Finish(IsWholeTour(completedShare) ? SafePurchaseOutcome.Completed : SafePurchaseOutcome.Expired, completedShare, now);
    }

    public bool IsDue(decimal completedShare, DateTime now)
    {
        return IsWholeTour(completedShare) || now >= Deadline;
    }

    // An ongoing purchase in the last 24 hours before its deadline.
    public bool IsExpiring(DateTime now)
    {
        return Outcome is null && now < Deadline && Deadline - now <= TimeSpan.FromHours(24);
    }

    public bool GivesAccess()
    {
        return Outcome is null or SafePurchaseOutcome.Completed;
    }

    private void Finish(SafePurchaseOutcome outcome, decimal completedShare, DateTime now)
    {
        Outcome = outcome;
        ConcludedAt = now;
        FinalPrice = PriceFor(completedShare);
    }

    private void EnsureIsOngoing()
    {
        if (Outcome is not null)
        {
            throw new DomainException("The safe purchase has already been concluded.");
        }
    }

    private static bool IsWholeTour(decimal completedShare)
    {
        return completedShare >= 1;
    }

    // Halves round up. A share such as 1/12 has no exact decimal value, so the tiny error is removed first.
    private static int RoundToWholeEc(decimal amount)
    {
        return (int)Math.Round(Math.Round(amount, 10), MidpointRounding.AwayFromZero);
    }
}
