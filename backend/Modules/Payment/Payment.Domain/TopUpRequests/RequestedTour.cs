using Shared.Domain.Exceptions;

namespace Payment.Domain.TopUpRequests;

public sealed record RequestedTour
{
    public Guid TourId { get; private init; }
    public string Name { get; private init; } = "";
    public int Price { get; private init; }

    private RequestedTour() { }

    // The price is nullable because a tour that is not for sale (free or a draft) has none.
    public RequestedTour(Guid tourId, string name, int? price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A requested tour requires a name.");
        }
        if (price is null || price <= 0)
        {
            throw new DomainException("A requested tour requires a price in whole EC greater than zero.");
        }

        TourId = tourId;
        Name = name;
        Price = price.Value;
    }
}
