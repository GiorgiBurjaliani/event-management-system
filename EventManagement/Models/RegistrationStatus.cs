namespace EventManagement.Models;
public class RegistrationStatus
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public List<Registration> Registrations { get; set; } = new();
}