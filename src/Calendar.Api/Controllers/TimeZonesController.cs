using Calendar.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Calendar.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TimeZonesController : ControllerBase
{
    private readonly ITimeZoneService _tzService;

    public TimeZonesController(ITimeZoneService tzService)
    {
        _tzService = tzService;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? throw new InvalidOperationException("User id missing"));

    public record ChangeTimeZoneRequest(string NewTimeZoneId);

    [HttpPost("change")]
    public async Task<IActionResult> Change([FromBody] ChangeTimeZoneRequest request, CancellationToken ct)
    {
        await _tzService.ChangeUserTimeZoneAsync(GetUserId(), request.NewTimeZoneId, ct);
        return NoContent();
    }
}