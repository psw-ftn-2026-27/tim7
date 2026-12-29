namespace Payment.Application.SafePurchaseManagement;

public sealed record SafePurchaseTourDto(Guid TourId, string Name, int Price, bool IsEnabled);
