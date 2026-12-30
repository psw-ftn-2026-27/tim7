namespace Payment.Application.PromotionSuggesting;

// The products the author saw in the suggestion; the percentage and the period are never sent.
public sealed record AcceptPromotionDto(List<Guid> ProductIds);
