namespace Calendar.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#000000";

    public Guid? UserId { get; set; }
    public User? User { get; set; }
}