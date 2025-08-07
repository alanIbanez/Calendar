namespace Calendar.Domain.Entities;

public class UserTimeZone : BaseEntity
{
    public Guid UserId { get; set; }
    public User? User { get; set; }

    public string TimeZoneId { get; set; } = "UTC"; // IANA TZ like "Europe/Madrid"
    public bool IsActive { get; set; }
    public DateTimeOffset FromUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ToUtc { get; set; }
}