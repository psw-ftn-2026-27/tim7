namespace Payment.Application.DiscountManagement;

// Used to create a discount and to change one. Start and End are expected in UTC.
public sealed record DiscountInputDto(List<Guid> ProductIds, int Percentage, DateTime Start, DateTime End);
