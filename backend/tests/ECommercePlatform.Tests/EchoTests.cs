using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ECommercePlatform.Tests;

public class EchoTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Echo_with_whitespace_only_text_is_refused()
    {
        var response = await factory.CreateClient().GetAsync("/api/echo/%20%20%20");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var message = problem.RootElement.GetProperty("errors").GetProperty("text")[0].GetString();
        Assert.Equal("text must not be blank.", message);
    }
}
