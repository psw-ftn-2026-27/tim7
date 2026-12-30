namespace Payment.Domain.Promotions;

// An author's product that is for sale now; the price is in EC, without a discount.
public sealed record PromotionCandidate(Guid EntityId, string Name, int Price);
