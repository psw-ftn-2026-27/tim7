namespace Payment.Application.TourPurchasing;

public sealed record DiscountedTourDto(Guid TourId, string Name, int Percentage, int OriginalPrice, int DiscountedPrice);
