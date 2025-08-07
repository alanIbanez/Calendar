using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Calendar.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AnnouncementsController : ControllerBase
{
    private readonly IRepository<Announcement> _announcements;

    public AnnouncementsController(IRepository<Announcement> announcements)
    {
        _announcements = announcements;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Announcement>>> List(CancellationToken ct)
        => Ok(await _announcements.ListAsync(null, ct));

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<Announcement>>> Active(CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var items = await _announcements.ListAsync(a => a.IsActive && a.StartDate <= today && a.EndDate >= today, ct);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<Announcement>> Create([FromBody] Announcement entity, CancellationToken ct)
    {
        var created = await _announcements.AddAsync(entity, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Announcement>> Get(Guid id, CancellationToken ct)
    {
        var item = await _announcements.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Announcement entity, CancellationToken ct)
    {
        entity.Id = id;
        await _announcements.UpdateAsync(entity, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _announcements.GetByIdAsync(id, ct);
        if (existing is null) return NotFound();
        await _announcements.DeleteAsync(existing, ct);
        return NoContent();
    }
}