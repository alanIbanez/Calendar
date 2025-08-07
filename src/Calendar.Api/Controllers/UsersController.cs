using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Calendar.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Calendar.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _users;

    public UsersController(IUserRepository users)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> List(CancellationToken ct)
    {
        var items = await _users.ListAsync(null, ct);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<User>> Get(Guid id, CancellationToken ct)
    {
        var item = await _users.GetByIdAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }
}