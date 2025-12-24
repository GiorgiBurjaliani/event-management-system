namespace EventManagement.Models;

public class EventType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public List<Event> Events { get; set; } = new();
}
