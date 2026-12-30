namespace Payment.Application.SalesAnalytics;

// AveragePrice and DiscountShare (a percentage from 0 to 100) are not rounded, and are null when there are no sales.
public sealed record SalesAnalyticsDto(
    int SaleCount,
    int Revenue,
    int BuyerCount,
    decimal? AveragePrice,
    decimal? DiscountShare,
    List<WeeklyRevenueDto> WeeklyRevenues);
