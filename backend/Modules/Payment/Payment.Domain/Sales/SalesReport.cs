namespace Payment.Domain.Sales;

// The average price and the discount share (a percentage from 0 to 100) are null when there are no sales.
public sealed record SalesReport(
    int SaleCount,
    int Revenue,
    int BuyerCount,
    decimal? AveragePrice,
    decimal? DiscountShare,
    IReadOnlyList<WeeklyRevenue> WeeklyRevenues);
