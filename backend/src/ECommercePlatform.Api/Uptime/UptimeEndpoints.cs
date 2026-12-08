using Humanizer;

namespace ECommercePlatform.Api.Uptime;

public static class UptimeEndpoints
{
    public static WebApplication MapUptime(this WebApplication app)
    {
        app.MapGet("/api/uptime", (TimeProvider clock, ServiceStartedAt startedAt) =>
        {
            var elapsed = clock.GetUtcNow() - startedAt.Value;
            return Results.Ok(new UptimeResponse(elapsed.Humanize(precision: 2)));
        });

        return app;
    }
}

public sealed record UptimeResponse(string Uptime);
