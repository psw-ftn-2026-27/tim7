using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed record DiscountedProduct
{
    public Guid EntityId { get; private init; }
    public DiscountedProductKind Kind { get; private init; }
    public string Name { get; private init; } = "";

    private DiscountedProduct() { }

    public DiscountedProduct(Guid entityId, DiscountedProductKind kind, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A discounted product requires a name.");
        }

        EntityId = entityId;
        Kind = kind;
        Name = name;
    }
}
