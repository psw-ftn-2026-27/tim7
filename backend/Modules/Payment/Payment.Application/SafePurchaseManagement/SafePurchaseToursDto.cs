namespace Payment.Application.SafePurchaseManagement;

// The minimum price percentage and the deadline are the same for all tours.
public sealed record SafePurchaseToursDto(int MinimumPricePercentage, int DeadlineInDays, List<SafePurchaseTourDto> Tours);
