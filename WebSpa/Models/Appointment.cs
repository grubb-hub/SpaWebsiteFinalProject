using WebSpa.Models;

public class Appointment
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string Time { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Service? Service { get; set; }
}
