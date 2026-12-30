namespace Payment.Application.SafePurchasing;

// Exactly one of the two is set: Progress while the purchase is ongoing, Outcome once it is concluded.
// After the deadline Progress stays set until the system concludes the purchase.
public sealed record SafePurchaseDto(
    Guid TourId,
    string TourName,
    int FullPrice,
    int MinimumPrice,
    DateTime Deadline,
    SafePurchaseProgressDto? Progress,
    SafePurchaseOutcomeDto? Outcome);
