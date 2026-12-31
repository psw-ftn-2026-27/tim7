namespace Exploration.Application.LocationSearchAnalytics;

// Kind is Difficulty, Tag or PriceRange. For a price range the value reads "10-50", "10-" (no upper bound) or "-50" (no lower bound).
public sealed record FilterUsageDto(string Kind, string Value, int QueryCount);
