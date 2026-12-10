namespace Payment.Application.DiscountManagement;

// End is exclusive; PurchaseCount counts the purchases of all products of the discount together.
public sealed record SalesPeriodDto(DateTime Start, DateTime End, int PurchaseCount);
