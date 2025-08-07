using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Calendar.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IRepository<Category> _categories;

    public CategoriesController(IRepository<Category> categories)
    {
        _categories = categories;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name) ?? throw new InvalidOperationException("User id missing"));

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> List(CancellationToken ct)
    {
        var userId = GetUserId();
        var items = await _categories.ListAsync(c => c.UserId == null || c.UserId == userId, ct);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<Category>> Create([FromBody] Category category, CancellationToken ct)
    {
        category.UserId = GetUserId();
        var created = await _categories.AddAsync(category, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Category>> Get(Guid id, CancellationToken ct)
    {
        var item = await _categories.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Category category, CancellationToken ct)
    {
        category.Id = id;
        await _categories.UpdateAsync(category, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _categories.GetByIdAsync(id, ct);
        if (existing is null) return NotFound();
        await _categories.DeleteAsync(existing, ct);
        return NoContent();
    }
}