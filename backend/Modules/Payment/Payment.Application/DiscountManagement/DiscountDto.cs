using Payment.Domain.Discounts;

namespace Payment.Application.DiscountManagement;

// Status is derived from the period at the moment of reading; End is the actual end for an early ended discount.
public sealed record DiscountDto(Guid Id, List<DiscountedProductDto> Products, int Percentage, DateTime Start, DateTime End, DiscountStatus Status);
