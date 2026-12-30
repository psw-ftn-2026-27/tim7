using Payment.Domain.Promotions;

namespace Payment.Application.PromotionSuggesting;

// NoSuggestionReason is null when there are suggested products, and present when there are none.
public sealed record PromotionSuggestionDto(
    List<LeastSoldProductDto> LeastSoldProducts,
    List<SuggestedProductDto> SuggestedProducts,
    int Percentage,
    int LengthInDays,
    NoSuggestionReason? NoSuggestionReason);
