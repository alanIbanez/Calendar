using Calendar.Domain.Entities;
using Calendar.Domain.Repositories;
using Calendar.Domain.Services;

namespace Calendar.Application.Services;

public class TimeZoneService : ITimeZoneService
{
    private readonly IRepository<UserTimeZone> _userTimeZones;
    private readonly IRepository<Event> _events;
    private readonly IRepository<User> _users;

    public TimeZoneService(IRepository<UserTimeZone> userTimeZones, IRepository<Event> eventsRepo, IRepository<User> users)
    {
        _userTimeZones = userTimeZones;
        _events = eventsRepo;
        _users = users;
    }

    public async Task SetInitialTimeZoneAsync(Guid userId, string timeZoneId, CancellationToken ct = default)
    {
        await _userTimeZones.AddAsync(new UserTimeZone
        {
            UserId = userId,
            TimeZoneId = timeZoneId,
            IsActive = true,
            FromUtc = DateTimeOffset.UtcNow
        }, ct);
    }

    public async Task ChangeUserTimeZoneAsync(Guid userId, string newTimeZoneId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct) ?? throw new InvalidOperationException("User not found");
        if (user.TimeZoneId == newTimeZoneId) return;

        var activeZones = await _userTimeZones.ListAsync(z => z.UserId == userId && z.IsActive, ct);
        foreach (var z in activeZones)
        {
            z.IsActive = false;
            z.ToUtc = DateTimeOffset.UtcNow;
            await _userTimeZones.UpdateAsync(z, ct);
        }

        await _userTimeZones.AddAsync(new UserTimeZone
        {
            UserId = userId,
            TimeZoneId = newTimeZoneId,
            IsActive = true,
            FromUtc = DateTimeOffset.UtcNow
        }, ct);

        await AdjustExistingEventsAsync(user, user.TimeZoneId, newTimeZoneId, ct);

        user.TimeZoneId = newTimeZoneId;
        await _users.UpdateAsync(user, ct);
    }

    private async Task AdjustExistingEventsAsync(User user, string oldTimeZoneId, string newTimeZoneId, CancellationToken ct)
    {
        var events = await _events.ListAsync(e => e.UserId == user.Id, ct);
        foreach (var ev in events)
        {
            var oldLocalStart = ConvertUtcToLocal(ev.StartDateTimeUtc, oldTimeZoneId);
            var oldLocalEnd = ConvertUtcToLocal(ev.EndDateTimeUtc, oldTimeZoneId);

            var newStartUtc = ConvertLocalToUtc(oldLocalStart, newTimeZoneId);
            var newEndUtc = ConvertLocalToUtc(oldLocalEnd, newTimeZoneId);

            ev.StartDateTimeUtc = newStartUtc;
            ev.EndDateTimeUtc = newEndUtc;
            await _events.UpdateAsync(ev, ct);
        }
    }

    private static DateTime ConvertUtcToLocal(DateTimeOffset utcInstant, string timeZoneId)
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        return TimeZoneInfo.ConvertTime(utcInstant.UtcDateTime, tz);
    }

    private static DateTimeOffset ConvertLocalToUtc(DateTime localTime, string timeZoneId)
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var offset = tz.GetUtcOffset(localTime);
        return new DateTimeOffset(localTime, offset).ToUniversalTime();
    }
}