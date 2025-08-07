using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Calendar.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly IRepository<Notification> _notifications;

    public NotificationsController(IRepository<Notification> notifications)
    {
        _notifications = notifications;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? throw new InvalidOperationException("User id missing"));

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Notification>>> List(CancellationToken ct)
    {
        var userId = GetUserId();
        var items = await _notifications.ListAsync(n => n.UserId == userId, ct);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<Notification>> Create([FromBody] Notification entity, CancellationToken ct)
    {
        entity.UserId = GetUserId();
        var created = await _notifications.AddAsync(entity, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Notification>> Get(Guid id, CancellationToken ct)
    {
        var item = await _notifications.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Notification entity, CancellationToken ct)
    {
        entity.Id = id;
        entity.UserId = GetUserId();
        await _notifications.UpdateAsync(entity, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _notifications.GetByIdAsync(id, ct);
        if (existing is null) return NotFound();
        await _notifications.DeleteAsync(existing, ct);
        return NoContent();
    }
}