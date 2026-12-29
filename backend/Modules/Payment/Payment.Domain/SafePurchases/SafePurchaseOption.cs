using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.SafePurchases;

public sealed class SafePurchaseOption : AggregateRoot
{
    // The same for all tours; the author cannot change them.
    public const int MinimumPricePercentage = 30;
    public const int DeadlineInDays = 14;

    public Guid TourId { get; private set; }
    public Guid AuthorId { get; private set; }
    public bool IsEnabled { get; private set; }

    private SafePurchaseOption() { }

    public SafePurchaseOption(Guid tourId, Guid authorId) : base(Guid.NewGuid())
    {
        TourId = tourId;
        AuthorId = authorId;
        IsEnabled = false;
    }

    // Whether the tour is for sale, published and paid, is what the application learns through the Exploration contract.
    public void TurnOn(Guid authorId, bool isForSale)
    {
        EnsureIsAuthor(authorId);
        EnsureIsForSale(isForSale);

        IsEnabled = true;
    }

    // Holds only for new purchases; the ones already started finish under the same terms.
    public void TurnOff(Guid authorId, bool isForSale)
    {
        EnsureIsAuthor(authorId);
        EnsureIsForSale(isForSale);

        IsEnabled = false;
    }

    private void EnsureIsAuthor(Guid authorId)
    {
        if (authorId != AuthorId)
        {
            throw new DomainException("Only the author of the tour can manage its safe purchase.");
        }
    }

    private static void EnsureIsForSale(bool isForSale)
    {
        if (!isForSale)
        {
            throw new DomainException("Safe purchase can only be managed for a published paid tour.");
        }
    }
}
