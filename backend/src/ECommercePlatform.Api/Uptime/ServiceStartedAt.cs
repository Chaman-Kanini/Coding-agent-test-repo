namespace ECommercePlatform.Api.Uptime;

// Captured once at startup. Wrapped in its own type so tests can replace it without touching the clock.
public sealed record ServiceStartedAt(DateTimeOffset Value);
