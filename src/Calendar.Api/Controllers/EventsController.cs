using Calendar.Domain.Entities;
using Calendar.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Calendar.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? throw new InvalidOperationException("User id missing"));

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Event>>> List(CancellationToken ct)
    {
        var items = await _eventService.ListAsync(GetUserId(), ct);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Event>> Get(Guid id, CancellationToken ct)
    {
        var item = await _eventService.GetAsync(GetUserId(), id, ct);
        if (item is null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Event>> Create([FromBody] Event ev, CancellationToken ct)
    {
        var created = await _eventService.CreateAsync(GetUserId(), ev, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Event ev, CancellationToken ct)
    {
        ev.Id = id;
        await _eventService.UpdateAsync(GetUserId(), ev, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _eventService.DeleteAsync(GetUserId(), id, ct);
        return NoContent();
    }
}