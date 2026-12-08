using ECommercePlatform.Api.Middleware;
using ECommercePlatform.Api.Uptime;
using ECommercePlatform.Application;
using ECommercePlatform.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddConsole();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(new ServiceStartedAt(DateTimeOffset.UtcNow));

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapUptime();
app.MapControllers();

app.Run();

public partial class Program;
