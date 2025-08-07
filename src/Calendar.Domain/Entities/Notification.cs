namespace Calendar.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public User? User { get; set; }

    public Guid? EventId { get; set; }
    public Event? Event { get; set; }

    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTimeOffset NotifyAtUtc { get; set; }
}