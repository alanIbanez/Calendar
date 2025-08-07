namespace Calendar.Domain.Services;

public interface ITimeZoneService
{
    Task SetInitialTimeZoneAsync(Guid userId, string timeZoneId, CancellationToken ct = default);
    Task ChangeUserTimeZoneAsync(Guid userId, string newTimeZoneId, CancellationToken ct = default);
}