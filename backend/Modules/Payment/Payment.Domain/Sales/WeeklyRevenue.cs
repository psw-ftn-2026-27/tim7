namespace Payment.Domain.Sales;

public sealed record WeeklyRevenue(SalesPeriod Week, int Revenue);
