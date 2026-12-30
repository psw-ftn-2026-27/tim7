namespace Payment.Application.SafePurchasing;

// What the tourist would pay and get back by stopping after this many completed key points.
public sealed record PricePointDto(int CompletedKeyPoints, int Price, int Refund);
