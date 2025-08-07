using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Calendar.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IRepository<Role> _roles;

    public RolesController(IRepository<Role> roles)
    {
        _roles = roles;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Role>>> List(CancellationToken ct) => Ok(await _roles.ListAsync(null, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Role>> Get(Guid id, CancellationToken ct)
    {
        var item = await _roles.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Role>> Create([FromBody] Role role, CancellationToken ct)
    {
        var created = await _roles.AddAsync(role, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Role role, CancellationToken ct)
    {
        role.Id = id;
        await _roles.UpdateAsync(role, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _roles.GetByIdAsync(id, ct);
        if (existing is null) return NotFound();
        await _roles.DeleteAsync(existing, ct);
        return NoContent();
    }
}