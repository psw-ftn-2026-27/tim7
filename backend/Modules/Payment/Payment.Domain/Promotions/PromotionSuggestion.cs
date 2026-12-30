namespace Payment.Domain.Promotions;

// Never stored. The reason is null when there are suggested products, and present when there are none.
public sealed record PromotionSuggestion(
    IReadOnlyList<LeastSoldProduct> LeastSoldProducts,
    IReadOnlyList<SuggestedProduct> SuggestedProducts,
    NoSuggestionReason? NoSuggestionReason);
