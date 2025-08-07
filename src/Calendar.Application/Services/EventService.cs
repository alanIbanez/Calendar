using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Calendar.Domain.Services;

namespace Calendar.Application.Services;

public class EventService : IEventService
{
    private readonly IRepository<Event> _events;
    private readonly IRepository<Category> _categories;

    public EventService(IRepository<Event> eventsRepository, IRepository<Category> categories)
    {
        _events = eventsRepository;
        _categories = categories;
    }

    public async Task<Event> CreateAsync(Guid userId, Event ev, CancellationToken ct = default)
    {
        if (ev.EndDateTimeUtc <= ev.StartDateTimeUtc)
            throw new InvalidOperationException("EndDateTime must be greater than StartDateTime");
        var category = await _categories.GetByIdAsync(ev.CategoryId, ct);
        if (category == null) throw new InvalidOperationException("Category not found");
        ev.UserId = userId;
        return await _events.AddAsync(ev, ct);
    }

    public Task<Event?> GetAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        return _events.GetByIdAsync(id, ct);
    }

    public async Task<IReadOnlyList<Event>> ListAsync(Guid userId, CancellationToken ct = default)
    {
        return await _events.ListAsync(e => e.UserId == userId, ct);
    }

    public async Task UpdateAsync(Guid userId, Event ev, CancellationToken ct = default)
    {
        if (ev.EndDateTimeUtc <= ev.StartDateTimeUtc)
            throw new InvalidOperationException("EndDateTime must be greater than StartDateTime");
        var existing = await _events.GetByIdAsync(ev.Id, ct) ?? throw new InvalidOperationException("Event not found");
        if (existing.UserId != userId) throw new UnauthorizedAccessException();
        existing.Title = ev.Title;
        existing.Description = ev.Description;
        existing.StartDateTimeUtc = ev.StartDateTimeUtc;
        existing.EndDateTimeUtc = ev.EndDateTimeUtc;
        existing.CategoryId = ev.CategoryId;
        await _events.UpdateAsync(existing, ct);
    }

    public async Task DeleteAsync(Guid userId, Guid id, CancellationToken ct = default)
    {
        var existing = await _events.GetByIdAsync(id, ct) ?? throw new InvalidOperationException("Event not found");
        if (existing.UserId != userId) throw new UnauthorizedAccessException();
        await _events.DeleteAsync(existing, ct);
    }
}