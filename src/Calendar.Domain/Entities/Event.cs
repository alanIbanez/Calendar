namespace Calendar.Domain.Entities;

public class Event : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Store in UTC
    public DateTimeOffset StartDateTimeUtc { get; set; }
    public DateTimeOffset EndDateTimeUtc { get; set; }

    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    public Guid UserId { get; set; }
    public User? User { get; set; }
}