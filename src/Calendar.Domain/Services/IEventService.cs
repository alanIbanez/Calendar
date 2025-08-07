using Calendar.Domain.Entities;

namespace Calendar.Domain.Services;

public interface IEventService
{
    Task<Event> CreateAsync(Guid userId, Event ev, CancellationToken ct = default);
    Task<Event?> GetAsync(Guid userId, Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Event>> ListAsync(Guid userId, CancellationToken ct = default);
    Task UpdateAsync(Guid userId, Event ev, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid id, CancellationToken ct = default);
}