namespace InternalNotifications.Models;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}