namespace Calendar.Domain.Entities;

public class Role : BaseEntity
{
    public string Description { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}