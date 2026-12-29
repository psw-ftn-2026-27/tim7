namespace Host.Api.Health;

// Read by anyone, so it says only whether the application works, never which database failed or why.
public sealed record HealthDto(string Version, bool IsHealthy);
