using System.Net.Http.Json;
using ECommercePlatform.Api.Uptime;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace ECommercePlatform.Tests;

public class UptimeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Uptime_reports_elapsed_time_in_words()
    {
        var startedAt = new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);
        var now = startedAt.AddDays(3).AddHours(2);

        var client = factory.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
        {
            services.RemoveAll<ServiceStartedAt>();
            services.AddSingleton(new ServiceStartedAt(startedAt));
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(new FixedClock(now));
        })).CreateClient();

        var response = await client.GetAsync("/api/uptime");

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<UptimeBody>();
        Assert.Equal("3 days, 2 hours", body?.Uptime);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed record UptimeBody(string Uptime);
}
