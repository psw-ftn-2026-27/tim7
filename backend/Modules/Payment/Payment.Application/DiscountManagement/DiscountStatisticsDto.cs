namespace Payment.Application.DiscountManagement;

public sealed record DiscountStatisticsDto(List<DiscountedProductDto> Products, SalesPeriodDto During, SalesPeriodDto Before);
