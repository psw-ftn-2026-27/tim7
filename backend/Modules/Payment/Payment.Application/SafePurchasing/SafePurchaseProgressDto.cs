namespace Payment.Application.SafePurchasing;

// The price path starts with no completed key points and ends with the whole tour.
public sealed record SafePurchaseProgressDto(int CompletedKeyPoints, int CurrentPrice, int CurrentRefund, List<PricePointDto> PricePath);
