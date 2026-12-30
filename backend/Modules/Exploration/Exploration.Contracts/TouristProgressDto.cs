namespace Exploration.Contracts;

// CompletedKeyPoints comes from the best session, the one with the most completed key points; sessions are never added up.
public sealed record TouristProgressDto(int CompletedKeyPoints, int TotalKeyPoints);
