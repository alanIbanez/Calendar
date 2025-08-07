namespace Calendar.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string TimeZoneId { get; set; } = "UTC"; // IANA TZ like "America/New_York"

    public Guid RoleId { get; set; }
    public Role? Role { get; set; }

    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<Event> Events { get; set; } = new List<Event>();
    public ICollection<UserTimeZone> UserTimeZones { get; set; } = new List<UserTimeZone>();
}