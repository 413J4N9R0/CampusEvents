namespace CampusEvents.Models;

public class Registration
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    public int EventId { get; set; }

    public Event Event { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}