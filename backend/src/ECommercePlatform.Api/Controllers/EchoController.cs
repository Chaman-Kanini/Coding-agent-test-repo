using Ardalis.GuardClauses;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Controllers;

public record EchoResponse(string Text);

[ApiController]
public class EchoController : ControllerBase
{
    [HttpGet("/api/echo/{text}")]
    public IActionResult Echo(string? text)
    {
        try
        {
            Guard.Against.NullOrWhiteSpace(text);
        }
        catch (ArgumentException)
        {
            ModelState.AddModelError(nameof(text), "text must not be blank.");
            return ValidationProblem(ModelState);
        }

        return Ok(new EchoResponse(text));
    }
}
